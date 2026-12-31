using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Code.Core;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 已加载的一组单位帧。<see cref="Frames"/> 为全量帧数组（idle/walk/swim 混装，按 Sprite.name 取帧），
    /// <see cref="Groups"/> 按动画分组；<see cref="MainPath"/> 是与克隆 asset <c>texture_path_main</c> 对齐的虚拟路径，
    /// 反射注入时作为 <c>_cached_sprite_list</c> 的键。
    /// </summary>
    public sealed class LoadedUnitFrames
    {
        public string UnitId;
        public Sprite[] Frames;
        public Dictionary<UnitFrameAnim, List<Sprite>> Groups =
            new Dictionary<UnitFrameAnim, List<Sprite>>();
        public string MainPath;
        public float Ppu;
        public float PivotX;
        public float PivotY;

        public int FrameCount => Frames == null ? 0 : Frames.Length;

        /// <summary>分组帧名数组（赋给 asset.animation_idle/walk/swim）。</summary>
        public string[] Names(UnitFrameAnim pAnim)
        {
            List<Sprite> list;
            if (!Groups.TryGetValue(pAnim, out list) || list.Count == 0) return Array.Empty<string>();
            var names = new string[list.Count];
            for (int i = 0; i < list.Count; i++) names[i] = list[i].name;
            return names;
        }
    }

    /// <summary>
    /// 原创单位运行时帧加载器（路径①：磁盘 PNG → Texture2D → Sprite.Create → 反射写原版全局帧列表）。
    ///
    /// 目录约定：<c>GameResources/units/&lt;unitId&gt;/unit_sprites.json</c> + 各帧 PNG（清单 schema 见
    /// docs/原创单位帧加载器_实机验收清单.md）。磁盘读取 / 解码 / 容错 / 幂等缓存 / 多单位目录 / 路径穿越防护
    /// 在这里；帧名解析分组排序、清单校验、PNG 头判定在同目录纯逻辑层（可离线单测）。
    ///
    /// 纹理设置（对齐原版实体贴图）：<c>filterMode=Point</c> 硬边像素、<c>wrapMode=Clamp</c>、关闭 mipmap、
    /// 不压缩；PPU / pivot 取自清单，缺省 PPU=1、pivot 居中（脚底对齐候选 pivotY≈0.15，待实机校准）。
    /// </summary>
    public static class UnitFrameLoader
    {
        /// <summary>Resources / 缓存虚拟路径前缀（与原版 <c>actors/...</c> 命名空间隔离，避免串帧）。</summary>
        public const string UnitsRoot = "units";

        private const string ManifestName = "unit_sprites.json";
        private const float DefaultPpu = 1f;
        private const float DefaultPivotX = 0.5f;
        private const float DefaultPivotY = 0.5f;

        private static readonly Dictionary<string, LoadedUnitFrames> _cache = new Dictionary<string, LoadedUnitFrames>();
        private static readonly HashSet<string> _warnedMissing = new HashSet<string>();
        private static readonly HashSet<string> _warnedDecode = new HashSet<string>();

        /// <summary>加载指定单位帧；目录不存在静默返回 false，清单 / 帧损坏告警并跳过，不崩。</summary>
        public static bool TryLoad(string pUnitId, out LoadedUnitFrames pLoaded)
        {
            pLoaded = null;
            if (!UnitFramePathGuard.IsSafeUnitId(pUnitId)) return false;

            LoadedUnitFrames cached;
            if (_cache.TryGetValue(pUnitId, out cached) && cached != null)
            {
                pLoaded = cached;
                return true;
            }

            string dir = ModPaths.ResolveDir("GameResources", UnitsRoot, pUnitId);
            if (string.IsNullOrEmpty(dir)) return false; // 目录不存在：静默跳过

            UnitFrameManifest manifest = ReadManifest(Path.Combine(dir, ManifestName));
            if (manifest == null) return false;

            HashSet<string> existing = SafeEnumeratePngs(dir);
            UnitFrameValidationReport report = UnitFrameManifestValidator.Validate(manifest, existing);
            if (!report.Ok)
            {
                foreach (string err in report.Errors)
                {
                    if (_warnedMissing.Add(pUnitId + "|" + err))
                        DSDebug.Warning("[GeneCultivation] 单位帧清单校验失败：" + pUnitId + " — " + err);
                }
                return false;
            }
            foreach (string warn in report.Warnings)
            {
                if (_warnedMissing.Add(pUnitId + "|" + warn))
                    DSDebug.Warning("[GeneCultivation] 单位帧清单告警：" + pUnitId + " — " + warn);
            }

            var frames = new List<Sprite>();
            var groups = new Dictionary<UnitFrameAnim, List<Sprite>>
            {
                { UnitFrameAnim.Idle, new List<Sprite>() },
                { UnitFrameAnim.Walk, new List<Sprite>() },
                { UnitFrameAnim.Swim, new List<Sprite>() },
            };

            foreach (UnitFrameEntry entry in manifest.Frames)
            {
                string file = Path.Combine(dir, entry.File);
                Sprite sprite = LoadFileSprite(file, entry.Name, manifest.PivotX, manifest.PivotY, manifest.Ppu);
                if (sprite == null) continue;
                frames.Add(sprite);
                groups[entry.Anim].Add(sprite);
            }

            if (frames.Count == 0)
            {
                if (_warnedMissing.Add(pUnitId + "|no-frame"))
                    DSDebug.Warning("[GeneCultivation] 单位帧无可解码帧，跳过：" + pUnitId);
                return false;
            }

            pLoaded = new LoadedUnitFrames
            {
                UnitId = pUnitId,
                Frames = frames.ToArray(),
                Groups = groups,
                MainPath = VirtualMainPath(pUnitId),
                Ppu = manifest.Ppu,
                PivotX = manifest.PivotX,
                PivotY = manifest.PivotY,
            };
            _cache[pUnitId] = pLoaded;
            return true;
        }

        /// <summary>虚拟路径基底（<c>units/&lt;id&gt;/</c>），用于克隆 asset 的 texture_path_base。</summary>
        public static string VirtualBasePath(string pUnitId)
        {
            return UnitsRoot + "/" + pUnitId + "/";
        }

        /// <summary>虚拟主帧路径（<c>units/&lt;id&gt;/main</c>），与 container 取帧路径对齐，作缓存注入键。</summary>
        public static string VirtualMainPath(string pUnitId)
        {
            return UnitsRoot + "/" + pUnitId + "/main";
        }

        /// <summary>是否已在内存缓存（幂等重载判据）。</summary>
        public static bool HasCached(string pUnitId)
        {
            return !string.IsNullOrEmpty(pUnitId) && _cache.ContainsKey(pUnitId);
        }

        /// <summary>清内存缓存 + 反射注入条目（换世界 / 模组卸载 / 热重载调用）。</summary>
        public static void ClearAll()
        {
            _cache.Clear();
            UnitFrameSpriteCache.ClearAll();
        }

        private static HashSet<string> SafeEnumeratePngs(string pDir)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                string[] files = Directory.GetFiles(pDir, "*.png");
                foreach (string f in files)
                {
                    string name = Path.GetFileName(f);
                    if (UnitFramePathGuard.IsSafeRelativeFile(name)) set.Add(name);
                }
            }
            catch (Exception e)
            {
                Safe.Report("UnitFrameLoader", e);
            }
            return set;
        }

        private static UnitFrameManifest ReadManifest(string pPath)
        {
            if (!File.Exists(pPath))
            {
                if (_warnedMissing.Add(pPath))
                    DSDebug.Warning("[GeneCultivation] 单位帧清单缺失：" + pPath);
                return null;
            }

            try
            {
                ManifestDto dto = JsonConvert.DeserializeObject<ManifestDto>(File.ReadAllText(pPath));
                if (dto == null)
                {
                    WarnOnce(pPath, "清单反序列化结果为空");
                    return null;
                }

                var manifest = new UnitFrameManifest();
                if (dto.Default != null)
                {
                    manifest.PivotX = dto.Default.PivotX ?? DefaultPivotX;
                    manifest.PivotY = dto.Default.PivotY ?? DefaultPivotY;
                    manifest.Ppu = dto.Default.Ppu ?? DefaultPpu;
                    manifest.CellW = dto.Default.CellW ?? 0;
                    manifest.CellH = dto.Default.CellH ?? 0;
                    manifest.FilterMode = string.IsNullOrEmpty(dto.Default.FilterMode) ? "Point" : dto.Default.FilterMode;
                }

                if (dto.Animations != null)
                {
                    foreach (var kv in dto.Animations)
                    {
                        UnitFrameAnim anim;
                        if (UnitFrameNameParser.TryParse(kv.Key + "_0", out anim, out _))
                            manifest.Animations[anim] = kv.Value;
                    }
                }

                if (dto.Frames != null)
                {
                    foreach (FrameDto fd in dto.Frames)
                    {
                        if (fd == null || string.IsNullOrEmpty(fd.Name)) continue;
                        var entry = new UnitFrameEntry
                        {
                            File = fd.File,
                            Name = fd.Name,
                            Bbox = fd.Bbox,
                        };
                        if (!UnitFrameNameParser.TryParse(fd.Name, out var anim, out int seq))
                        {
                            // 帧名非法：交给校验层报错，这里先占位。
                            entry.Anim = UnitFrameAnim.Idle;
                            entry.Seq = -1;
                        }
                        else
                        {
                            entry.Anim = anim;
                            entry.Seq = seq;
                        }
                        manifest.Frames.Add(entry);
                    }
                }
                return manifest;
            }
            catch (Exception e)
            {
                Safe.Report("UnitFrameLoader", e);
                WarnOnce(pPath, "清单解析异常：" + e.GetType().Name);
                return null;
            }
        }

        private static Sprite LoadFileSprite(string pFile, string pFrameName, float pPivotX, float pPivotY, float pPpu)
        {
            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(pFile);
            }
            catch (Exception e)
            {
                Safe.Report("UnitFrameLoader", e);
                WarnOnce(pFile, "读取失败");
                return null;
            }

            PngHeaderInfo head = PngHeaderInspector.Inspect(bytes);
            if (!head.Valid)
            {
                WarnOnce(pFile, "PNG 头非法：" + head.Error);
                return null;
            }

            Texture2D tex = null;
            try
            {
                tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave,
                };
                if (!tex.LoadImage(bytes))
                {
                    WarnOnce(pFile, "贴图解码失败（" + bytes.Length + " 字节）");
                    UnityEngine.Object.Destroy(tex);
                    return null;
                }
                tex.Apply(false, true); // 不上传 mipmap，不重算 CPU 像素副本。

                Rect rect = new Rect(0f, 0f, tex.width, tex.height);
                Sprite sprite = Sprite.Create(tex, rect, new Vector2(pPivotX, pPivotY), pPpu, 0, SpriteMeshType.FullRect);
                sprite.name = pFrameName;
                return sprite;
            }
            catch (Exception e)
            {
                Safe.Report("UnitFrameLoader", e);
                if (tex != null) UnityEngine.Object.Destroy(tex);
                return null;
            }
        }

        private static void WarnOnce(string pKey, string pMessage)
        {
            if (_warnedDecode.Add(pKey))
                DSDebug.Warning("[GeneCultivation] 单位帧：" + Path.GetFileName(pKey) + " — " + pMessage);
        }

        // ---------------------------------------------------------- JSON DTO --

        private sealed class ManifestDto
        {
            [JsonProperty("Default")] public DefaultDto Default { get; set; }
            [JsonProperty("Animations")] public Dictionary<string, List<string>> Animations { get; set; }
            [JsonProperty("Frames")] public List<FrameDto> Frames { get; set; }
        }

        private sealed class DefaultDto
        {
            [JsonProperty("PivotX")] public float? PivotX { get; set; }
            [JsonProperty("PivotY")] public float? PivotY { get; set; }
            [JsonProperty("PixelsPerUnit")] public float? Ppu { get; set; }
            [JsonProperty("CellW")] public int? CellW { get; set; }
            [JsonProperty("CellH")] public int? CellH { get; set; }
            [JsonProperty("FilterMode")] public string FilterMode { get; set; }
        }

        private sealed class FrameDto
        {
            [JsonProperty("file")] public string File { get; set; }
            [JsonProperty("name")] public string Name { get; set; }
            [JsonProperty("anim")] public string Anim { get; set; }
            [JsonProperty("seq")] public int? Seq { get; set; }
            [JsonProperty("bbox")] public int[] Bbox { get; set; }
        }
    }
}
