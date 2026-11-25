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
        /// 常驻帧书上限（v0.59.40）：单套 24 帧 242px ≈ 5.6 MB（v0.59.39 起纹理不留 CPU 副本，只有 GPU 侧）。
        /// 8 → 10 的原因：v0.59.40 起 1188 条段规格也改用帧书，而领域帧书是 life=∞ 的常驻粒子、
        /// 一旦在播就回收不掉。领域最多占 6 本，若总量只有 8，就只剩 2 个位置给几十本单次演出帧书，
        /// 会每次施法都整本重读 24 张 PNG。10 本 ≈ 56 MB，给领域 6 + 演出轮转 4。
        /// 注意：life=∞ 的常驻粒子会让 <see cref="CombatFxCore.FramesInUse"/> 恒为 true，
        /// 因此常驻帧书不会被 Trim 掉——若全部被钉住，新请求直接回退程序化（见 <see cref="ReserveSlot"/>）。
        /// </summary>
        private const int MaxBooks = 10;

        /// <summary>绝对硬顶：软上限用尽且一本都回收不了时也不能再涨，否则内存无界。</summary>
        private const int HardCap = 12;

        /// <summary>腾不出位置后的静默期（秒）：期间新请求直接回退程序化，避免每帧反复读盘。</summary>
        private const float RefuseCoolDown = 3f;

        private static readonly Dictionary<string, ExternalFxBook> _books = new Dictionary<string, ExternalFxBook>();
        private static readonly HashSet<string> _misses = new HashSet<string>();
        /// <summary>LRU 顺序：头部最新。</summary>
        private static readonly List<string> _lru = new List<string>();

        /// <summary>进场预载队列：每帧最多装 1 套，把开战第一发的读盘尖峰挪到进场。</summary>
        private static readonly Queue<string> _warmQueue = new Queue<string>();
        private static MapBox _warmWorld;
        private static float _refuseUntil;
        private static int _peakBooks;
        private static int _evictions;
        private static int _loads;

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

            // v0.59.39：位置不够就先回收；一本都回收不了（全被 life=∞ 钉住）→ 本次回退程序化，
            // 而不是继续加载把内存顶爆。静默期内不再尝试，避免每帧读盘。
            if (Time.unscaledTime < _refuseUntil) return false;
            if (!ReserveSlot()) return false;

            pBook = Load(pId);
            if (pBook.Ready)
            {
                _books[pId] = pBook;
                _lru.Insert(0, pId);
                _loads++;
                if (_books.Count > _peakBooks) _peakBooks = _books.Count;
                Trim();
                return true;
            }

            _misses.Add(pId);
            return false;
        }

        /// <summary>为即将加载的新书腾位置；返回 false 表示已到硬顶且无可回收，调用方应回退。</summary>
        private static bool ReserveSlot()
        {
            if (_books.Count < MaxBooks) return true;
            if (_books.Count >= HardCap) return false;
            // 超出软上限：先试着回收一本（最久未用且不在播）
            if (EvictOne()) return true;
            _refuseUntil = Time.unscaledTime + RefuseCoolDown;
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
            int guard = 0;
            while (_books.Count > MaxBooks && guard++ <= HardCap + 4)
            {
                if (!EvictOne()) break;
            }
        }

        /// <summary>从 LRU 尾部回收一本"不在播"的帧书；全部被钉住时返回 false。</summary>
        private static bool EvictOne()
        {
            for (int i = _lru.Count - 1; i >= 0; i--)
            {
                string id = _lru[i];
                ExternalFxBook book;
                if (!_books.TryGetValue(id, out book)) { _lru.RemoveAt(i); continue; }
                if (CombatFxCore.FramesInUse(book.Frames)) continue;
                Unload(book);
                _books.Remove(id);
                _lru.RemoveAt(i);
                _evictions++;
                return true;
            }
            return false;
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
            _warmQueue.Clear();
            _warmWorld = null;
            _refuseUntil = 0f;
            _peakBooks = 0;
        }

        // ---------------------------------------------------------- 预载 --

        /// <summary>
        /// v0.59.39：世界进场后排入常驻帧书的预载队列（每帧最多装 1 套，见 <see cref="TickWarmUp"/>）。
        /// 只排入实际存在的目录，且不超过 <see cref="MaxBooks"/> 的一半——预载占满会把战斗特效挤出去。
        /// </summary>
        internal static void QueueDomainWarmUp()
        {
            _warmQueue.Clear();
            List<string> ids = ListIds();
            int budget = 4;      // 领域预载固定 4 本：留出至少 6 个位置给单次演出帧书
            for (int i = 0; i < ids.Count && budget > 0; i++)
            {
                if (!ids[i].StartsWith("gc_domain_", StringComparison.Ordinal)) continue;
                if (_books.ContainsKey(ids[i])) continue;
                _warmQueue.Enqueue(ids[i]);
                budget--;
            }
        }

        /// <summary>把一本帧书排进预载队列（去重、限量）。供领域帧书与超能帧书预载共用。</summary>
        internal static void QueueWarmUp(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return;
            if (_books.ContainsKey(pId) || _misses.Contains(pId) || _warmQueue.Contains(pId)) return;
            if (_warmQueue.Count >= MaxBooks) return;
            _warmQueue.Enqueue(pId);
        }

        /// <summary>每帧推进预载队列（CombatFxDirector.Tick 调用）：单帧只装 1 套，避免进场卡顿堆积。</summary>
        internal static void TickWarmUp()
        {
            MapBox w = World.world;
            if (w != _warmWorld)
            {
                _warmWorld = w;          // 换世界：重新排队，避免上一张图的预载待办留到新图
                _warmQueue.Clear();
                if (w != null)
                {
                    QueueDomainWarmUp();
                    ExternalFxWarmUp.QueueWorld();   // v0.59.40：这张图上真会出现的超能帧书
                }
            }
            if (_warmQueue.Count == 0) return;
            if (Time.unscaledTime < _refuseUntil) return;
            string id = _warmQueue.Dequeue();
            if (_books.ContainsKey(id) || _misses.Contains(id)) return;
            ExternalFxBook book;
            TryGet(id, out book);
        }

        /// <summary>诊断串（性能面板/日志用）：在册套数、峰值、回收次数、预载剩余。</summary>
        internal static string Stats()
        {
            int inUse = 0;
            foreach (ExternalFxBook book in _books.Values)
            {
                if (CombatFxCore.FramesInUse(book.Frames)) inUse++;
            }
            return "帧书 " + _books.Count + "/" + MaxBooks + "（在播 " + inUse
                + "，峰值 " + _peakBooks + "，累计加载 " + _loads + "，回收 " + _evictions
                + "，预载待办 " + _warmQueue.Count + "）";
        }

        /// <summary>诊断串（日志/图鉴用）：根目录是否命中、帧数或 miss。</summary>
        internal static string Diagnose(string pId)
        {
            if (_books.ContainsKey(pId)) return "fx=" + pId + " frames=" + _books[pId].FrameCount;
            if (_misses.Contains(pId)) return "fx=" + pId + " MISS";
            return "fx=" + pId + " NOT_LOADED";
        }

        private static List<string> _cachedIds;
        private static HashSet<string> _cachedIdSet;

        /// <summary>枚举已入库的外部帧书 id（effects 下含 PNG 的子目录），按名排序；结果缓存。</summary>
        internal static List<string> ListIds()
        {
            if (_cachedIds != null) return _cachedIds;
            _cachedIds = ScanIds();
            return _cachedIds;
        }

        /// <summary>
        /// v0.59.40：帧书 id 是否真的存在（只看目录，不加载、不进 miss 表）。
        /// 帧书自动匹配用：匹配器给一串候选，取第一个存在的，避免"匹配到不存在的 id → 回退程序化"。
        /// </summary>
        internal static bool Exists(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return false;
            if (_books.ContainsKey(pId)) return true;
            if (_cachedIdSet == null)
            {
                List<string> ids = ListIds();
                _cachedIdSet = new HashSet<string>(ids, StringComparer.Ordinal);
            }
            return _cachedIdSet.Contains(pId);
        }

        /// <summary>清掉目录枚举缓存，下次 <see cref="ListIds"/> 重新扫描（新素材入库后刷新用）。</summary>
        internal static void RefreshIds()
        {
            _cachedIds = null;
            _cachedIdSet = null;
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
                // v0.59.39：上传后立刻丢弃 CPU 侧像素副本（makeNoLongerReadable=true）。
                // LoadImage 会在托管堆外留一份和贴图等大的缓冲区：242×242 RGBA32 ≈ 234 KB/帧，
                // 8 套 24 帧 ≈ 45 MB 白占。外部帧书只用于渲染、从不 GetPixels，所以可以安全丢弃。
                // （图集 CombatFxArt.Atlas 仍保持可读——运行时还要往里写新图元。）
                tex.Apply(false, true);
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
