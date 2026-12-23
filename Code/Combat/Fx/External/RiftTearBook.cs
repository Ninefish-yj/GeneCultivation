using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Code.UI;

namespace Code.Combat.Fx
{
    // 虚空裂隙序列帧书加载器（精简版，仅服务 gc_space_tear 一套常驻裂隙帧）。
    // 加载策略与 GeneIconCache 双路一致：
    //   ① 文件：<模组根>/GameResources/effects/<id>/<id>_NN.png，逐帧 LoadImage 重建 Sprite；
    //   ② Resources：Resources.LoadAll<Sprite>("effects/<id>")（NML 已把 GameResources 挂入 Resources）；
    //   ③ 两路都无帧 → 返回 false，由编排层静默跳过，不打断裂隙数据流转。
    // 素材为本模组原创生产，不复制第三方模组贴图、形象或命名。
    internal struct RiftTearBook
    {
        internal Sprite[] Frames;
        internal float Fps;
        internal bool Loop;
        internal float PivotX;
        internal float PivotY;
        internal float Ppu;

        internal bool Ready { get { return Frames != null && Frames.Length > 0; } }
        internal int FrameCount { get { return Frames == null ? 0 : Frames.Length; } }
    }

    internal static class RiftTearBookLoader
    {
        private const string RootDir = "effects";
        private const float DefaultFps = 24f;
        private const float DefaultPpu = 64f;
        private const float CenterPivot = 0.5f;

        private static string _cachedId;
        private static RiftTearBook _cached;
        private static readonly HashSet<string> _warnedMiss = new HashSet<string>();
        private static readonly HashSet<string> _warnedDecode = new HashSet<string>();

        /// <summary>取裂隙帧书；无素材或帧不足时返回 false（调用方静默跳过）。</summary>
        internal static bool TryGet(string pId, out RiftTearBook pBook)
        {
            pBook = default(RiftTearBook);
            if (string.IsNullOrEmpty(pId)) return false;

            if (_cachedId == pId && _cached.Ready)
            {
                pBook = _cached;
                return true;
            }

            RiftTearBook book = Load(pId);
            if (!book.Ready) return false;

            _cachedId = pId;
            _cached = book;
            pBook = book;
            return true;
        }

        private static RiftTearBook Load(string pId)
        {
            string root = GeneIconCache.GetModRoot();
            string dir = string.IsNullOrEmpty(root)
                ? null
                : Path.Combine(root, "GameResources", RootDir, pId);

            RiftTearMeta meta = RiftTearMeta.Load(dir == null ? null : Path.Combine(dir, "sprites.json"));

            Sprite[] frames = LoadFromFiles(dir, pId, new Vector2(meta.PivotX, meta.PivotY), meta.Ppu);
            if (frames == null || frames.Length == 0) frames = LoadFromResources(pId);

            if (frames == null || frames.Length < 2)
            {
                if (_warnedMiss.Add(pId))
                    Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙帧书缺失或帧数不足，跳过演出：" + pId
                        + "（dir=" + (dir ?? "null") + "；" + GeneIconCache.Diagnose() + "）");
                return default(RiftTearBook);
            }

            RiftTearBook book = default(RiftTearBook);
            book.Frames = frames;
            book.Fps = meta.Fps;
            book.Loop = meta.Loop;
            book.PivotX = meta.PivotX;
            book.PivotY = meta.PivotY;
            book.Ppu = meta.Ppu;
            return book;
        }

        private static Sprite[] LoadFromFiles(string pDir, string pId, Vector2 pPivot, float pPpu)
        {
            if (string.IsNullOrEmpty(pDir) || !Directory.Exists(pDir)) return null;

            List<string> files = new List<string>();
            try
            {
                foreach (string file in Directory.GetFiles(pDir, pId + "_*.png"))
                {
                    files.Add(file);
                }
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("RiftTearBook", e);
                return null;
            }

            if (files.Count == 0) return null;
            files.Sort((a, b) => FrameNumber(a).CompareTo(FrameNumber(b)));

            List<Sprite> frames = new List<Sprite>();
            foreach (string file in files)
            {
                Sprite sp = LoadFileSprite(file, pPivot, pPpu);
                if (sp != null) frames.Add(sp);
            }
            return frames.Count > 0 ? frames.ToArray() : null;
        }

        private static Sprite[] LoadFromResources(string pId)
        {
            Sprite[] loaded;
            try
            {
                loaded = Resources.LoadAll<Sprite>(RootDir + "/" + pId);
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("RiftTearBook", e);
                return null;
            }

            if (loaded == null || loaded.Length == 0) return null;
            List<Sprite> frames = new List<Sprite>();
            foreach (Sprite sp in loaded)
            {
                if (sp != null) frames.Add(sp);
            }
            frames.Sort((a, b) => FrameNumber(a.name).CompareTo(FrameNumber(b.name)));
            return frames.Count > 0 ? frames.ToArray() : null;
        }

        private static Sprite LoadFileSprite(string pFile, Vector2 pPivot, float pPpu)
        {
            byte[] bytes = null;
            try
            {
                bytes = File.ReadAllBytes(pFile);
                Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                if (!tex.LoadImage(bytes))
                {
                    UnityEngine.Object.Destroy(tex);
                    if (_warnedDecode.Add(pFile))
                        Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙帧图解码失败：" + pFile + "，" + bytes.Length + " 字节");
                    return null;
                }
                // 上传后丢弃 CPU 侧像素副本：裂隙帧只用于渲染、从不 GetPixels。
                tex.Apply(false, true);
                Rect rect = new Rect(0f, 0f, tex.width, tex.height);
                return Sprite.Create(tex, rect, pPivot, pPpu, 0, SpriteMeshType.FullRect);
            }
            catch (Exception e)
            {
                if (_warnedDecode.Add(pFile))
                    Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙帧图读取/解码异常：" + pFile + "，"
                        + (bytes != null ? bytes.Length.ToString() : "0") + " 字节：" + e.GetType().Name + ": " + e.Message);
                Code.Core.Safe.Report("RiftTearBook", e);
                return null;
            }
        }

        private static int FrameNumber(string pName)
        {
            if (string.IsNullOrEmpty(pName)) return 0;
            string s = Path.GetFileNameWithoutExtension(pName);
            int i = s.Length - 1;
            while (i >= 0 && char.IsDigit(s[i])) i--;
            if (i + 1 >= s.Length) return 0;
            int n;
            int.TryParse(s.Substring(i + 1), out n);
            return n;
        }

        // ---------------------------------------------------------- 元数据 --

        private sealed class RiftTearMeta
        {
            internal float PivotX = CenterPivot;
            internal float PivotY = CenterPivot;
            internal float Ppu = DefaultPpu;
            internal bool Loop = false;
            internal float Fps = DefaultFps;

            private sealed class MetaDto
            {
                [JsonProperty("PivotX")] public float? PivotX { get; set; }
                [JsonProperty("PivotY")] public float? PivotY { get; set; }
                [JsonProperty("PixelsPerUnit")] public float? Ppu { get; set; }
                [JsonProperty("Loop")] public bool? Loop { get; set; }
                [JsonProperty("Fps")] public float? Fps { get; set; }
            }

            private sealed class MetaRoot
            {
                [JsonProperty("Default")] public MetaDto Default { get; set; }
            }

            internal static RiftTearMeta Load(string pJsonPath)
            {
                var meta = new RiftTearMeta();
                try
                {
                    if (string.IsNullOrEmpty(pJsonPath) || !File.Exists(pJsonPath)) return meta;
                    MetaRoot root = JsonConvert.DeserializeObject<MetaRoot>(File.ReadAllText(pJsonPath));
                    MetaDto dto = root != null ? root.Default : null;
                    if (dto == null) return meta;

                    if (dto.PivotX.HasValue) meta.PivotX = Mathf.Clamp01(dto.PivotX.Value);
                    if (dto.PivotY.HasValue) meta.PivotY = Mathf.Clamp01(dto.PivotY.Value);
                    if (dto.Ppu.HasValue && dto.Ppu.Value > 1f) meta.Ppu = dto.Ppu.Value;
                    if (dto.Loop.HasValue) meta.Loop = dto.Loop.Value;
                    if (dto.Fps.HasValue && dto.Fps.Value > 1f) meta.Fps = dto.Fps.Value;
                }
                catch (Exception e)
                { Code.Core.Safe.Report("RiftTearBook", e); }
                return meta;
            }
        }
    }
}
