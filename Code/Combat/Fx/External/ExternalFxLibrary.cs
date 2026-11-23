// ============================================================
// 文件: ExternalFxLibrary.cs
// 归属: Code.Combat.Fx.External
// 职责: 按特效 id 加载外部序列帧书（磁盘 PNG 优先，Resources 兜底），
//       帧号排序、meta 轴心/PPU 应用、结果缓存；素材缺失返回 false，
//       由调用方回退现有程序化图元。
// 加载策略（与 GeneIconCache 双路一致）：
//   ① 文件：<模组根>/GameResources/effects/<id>/<id>_NN.png，逐帧 LoadImage 重建 Sprite
//      （pivot / PPU 由 sprites.json 或清单默认值控制，不依赖导入器默认值）
//   ② Resources：Resources.LoadAll<Sprite>("effects/<id>")（NML 已把 GameResources 挂入 Resources）
//   ③ 两路都无帧 → 记入 miss，返回 false（调用方走程序化回退）
// 说明: 前后图层后缀 _back_ / _front_ 本轮不参与主层收集，留待图层分层接入。
// ============================================================
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Code.UI;

namespace Code.Combat.Fx
{
    /// <summary>外部序列帧门面：业务侧通过 <see cref="TryGet"/> 取帧书，不直接接触文件系统。</summary>
    internal static class ExternalFxLibrary
    {
        /// <summary>
        /// 常驻帧书上限（v0.59.34）：单套 24 帧 242px ≈ 5.6 MB。
        /// 6 套 ≈ 34 MB，够 4 套元素领域常驻 + 2 套单次演出轮转。
        /// 注意：life=∞ 的常驻粒子会让 <see cref="CombatFxCore.FramesInUse"/> 恒为 true，
        /// 因此常驻帧书不会被 Trim 掉——种类上限改由调用方（DomainFieldFx.MAX_BOOK_ELEMENTS）控制。
        /// </summary>
        private const int MaxBooks = 6;

        private static readonly Dictionary<string, ExternalFxBook> _books = new Dictionary<string, ExternalFxBook>();
        private static readonly HashSet<string> _misses = new HashSet<string>();
        /// <summary>LRU 顺序：头部最新。</summary>
        private static readonly List<string> _lru = new List<string>();

        /// <summary>取外部帧书；无素材或帧不足时返回 false（调用方回退程序化）。</summary>
        internal static bool TryGet(string pId, out ExternalFxBook pBook)
        {
            pBook = default(ExternalFxBook);
            if (string.IsNullOrEmpty(pId)) return false;

            ExternalFxBook cached;
            if (_books.TryGetValue(pId, out cached))
            {
                Touch(pId);
                pBook = cached;
                return cached.Ready;
            }
            if (_misses.Contains(pId)) return false;

            pBook = Load(pId);
            if (pBook.Ready)
            {
                _books[pId] = pBook;
                _lru.Insert(0, pId);
                Trim();
                return true;
            }

            _misses.Add(pId);
            return false;
        }

        private static void Touch(string pId)
        {
            int i = _lru.IndexOf(pId);
            if (i > 0)
            {
                _lru.RemoveAt(i);
                _lru.Insert(0, pId);
            }
        }

        /// <summary>超出上限时从尾部卸载；正在播放的帧书跳过（等它播完下一轮再收）。</summary>
        private static void Trim()
        {
            for (int i = _lru.Count - 1; i >= MaxBooks; i--)
            {
                string id = _lru[i];
                ExternalFxBook book;
                if (!_books.TryGetValue(id, out book)) { _lru.RemoveAt(i); continue; }
                if (CombatFxCore.FramesInUse(book.Frames)) continue;
                Unload(book);
                _books.Remove(id);
                _lru.RemoveAt(i);
            }
        }

        /// <summary>卸载帧书：销毁 Sprite 及其运行时贴图。</summary>
        private static void Unload(ExternalFxBook pBook)
        {
            if (pBook.Frames == null) return;
            for (int i = 0; i < pBook.Frames.Length; i++)
            {
                Sprite sp = pBook.Frames[i];
                if (sp == null) continue;
                Texture2D tex = sp.texture;
                UnityEngine.Object.Destroy(sp);
                if (tex != null) UnityEngine.Object.Destroy(tex);
            }
        }

        /// <summary>清空全部缓存（世界切换时调用，配合 <see cref="CombatFxCore.Clear"/>）。</summary>
        internal static void Clear()
        {
            foreach (ExternalFxBook book in _books.Values) Unload(book);
            _books.Clear();
            _lru.Clear();
        }

        /// <summary>诊断串（日志/图鉴用）：根目录是否命中、帧数或 miss。</summary>
        internal static string Diagnose(string pId)
        {
            if (_books.ContainsKey(pId)) return "fx=" + pId + " frames=" + _books[pId].FrameCount;
            if (_misses.Contains(pId)) return "fx=" + pId + " MISS";
            return "fx=" + pId + " NOT_LOADED";
        }

        private static List<string> _cachedIds;

        /// <summary>枚举已入库的外部帧书 id（effects 下含 PNG 的子目录），按名排序；结果缓存。</summary>
        internal static List<string> ListIds()
        {
            if (_cachedIds != null) return _cachedIds;
            _cachedIds = ScanIds();
            return _cachedIds;
        }

        /// <summary>清掉目录枚举缓存，下次 <see cref="ListIds"/> 重新扫描（新素材入库后刷新用）。</summary>
        internal static void RefreshIds()
        {
            _cachedIds = null;
            _misses.Clear();   // v0.59.8：允许新入库素材重试
        }

        private static List<string> ScanIds()
        {
            var result = new List<string>();
            string root = GeneIconCache.GetModRoot();
            if (string.IsNullOrEmpty(root)) return result;
            string dir = Path.Combine(root, "GameResources", ExternalFxSpec.RootDir);
            if (!Directory.Exists(dir)) return result;
            try
            {
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    if (Directory.GetFiles(sub, "*.png").Length > 0)
                        result.Add(Path.GetFileName(sub));
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 扫描特效目录失败: " + e.Message);
            }
            result.Sort(StringComparer.Ordinal);
            return result;
        }

        // ---------------------------------------------------------- 加载 --

        private static ExternalFxBook Load(string pId)
        {
            string root = GeneIconCache.GetModRoot();
            string dir = string.IsNullOrEmpty(root)
                ? null
                : Path.Combine(root, "GameResources", ExternalFxSpec.RootDir, pId);

            ExternalFxMeta meta = ExternalFxMeta.Load(
                dir == null ? null : Path.Combine(dir, "sprites.json"));

            Vector2 pivot = new Vector2(meta.PivotX, meta.PivotY);
            Sprite[] frames = LoadFromFiles(dir, pId, pivot, meta.Ppu);
            if (frames == null || frames.Length == 0) frames = LoadFromResources(pId);

            if (frames == null || frames.Length < 2)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 外部特效帧不足，回退程序化: " + pId);
                return default(ExternalFxBook);
            }

            ExternalFxBook book = default(ExternalFxBook);
            book.Frames = frames;
            book.Fps = meta.Fps;
            book.Loop = meta.Loop;
            book.PivotX = meta.PivotX;
            book.PivotY = meta.PivotY;
            book.Ppu = meta.Ppu;
            book.Layer = meta.Layer;
            book.Blend = meta.Blend;
            book.SourceId = pId;
            return book;
        }

        /// <summary>文件目录逐帧加载；目录不存在或无帧返回 null。</summary>
        private static Sprite[] LoadFromFiles(string pDir, string pId, Vector2 pPivot, float pPpu)
        {
            if (string.IsNullOrEmpty(pDir) || !Directory.Exists(pDir)) return null;

            List<string> files = new List<string>();
            try
            {
                foreach (string file in Directory.GetFiles(pDir, pId + "_*.png"))
                {
                    string name = Path.GetFileName(file);
                    if (name.Contains("_back_") || name.Contains("_front_")) continue;   // 前后图层留待分层接入
                    files.Add(file);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 扫描特效目录失败 " + pDir + ": " + e.Message);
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

        /// <summary>Resources 兜底（NML 挂载 GameResources 时）；Sprite 保留导入器轴心/PPU。</summary>
        private static Sprite[] LoadFromResources(string pId)
        {
            Sprite[] loaded;
            try
            {
                loaded = Resources.LoadAll<Sprite>(ExternalFxSpec.RootDir + "/" + pId);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] Resources 加载特效失败 " + pId + ": " + e.Message);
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

        // ---------------------------------------------------------- 单帧 --

        private static Sprite LoadFileSprite(string pFile, Vector2 pPivot, float pPpu)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(pFile);
                Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                if (!tex.LoadImage(bytes))
                {
                    UnityEngine.Object.Destroy(tex);
                    return null;
                }
                Rect rect = new Rect(0f, 0f, tex.width, tex.height);
                return Sprite.Create(tex, rect, pPivot, pPpu, 0, SpriteMeshType.FullRect);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 特效帧加载失败 " + pFile + ": " + e.Message);
                return null;
            }
        }

        /// <summary>取文件名（去扩展名）末尾连续数字作为帧号；无尾部数字返回 0。</summary>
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
    }
}
