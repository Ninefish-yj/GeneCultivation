using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 手绘组合帧书（.pxb）：素材源为用户认可的 slash8 样片，经暖色抠图后的分层手绘帧序列，
    /// 见 tools/pxfx_book/ 下的生成器与 GameResources/fx/ytbook/manifest.json。
    /// 纯 System.IO 读取（无 UnityEngine 依赖），离线渲染器与实机共用；按帧流式解码只缓存当前帧。
    ///
    /// 支持两代格式（同一后缀 .pxb，按头部版本字节分支）：
    ///   v1：16bit RGBA4444 + 16bit RLE，整画布逐帧存。体积大（480×270×43 帧要 1.7MB）。
    ///   v2：**逐帧裁透明边 + 包围盒偏移 + zlib**，两种像素模式——
    ///       mode=index：1 字节/像素 = 4bit 色板序号 + 4bit alpha（共享图集用，索引染色通路不变）；
    ///       mode=color：RGBA4444（手绘素材帧书用，颜色精度与 v1 完全一致，只裁边 + zlib）。
    ///     另有 slot→frame 索引表：完全相同的帧只存一份，播放帧数/节拍不变。
    /// 裁剪不改变画面：解码时把包围盒贴回原画布坐标，调用方的锚点/坐标一律不用改。
    ///
    /// 目录查找：统一走 Code.Core.ModPaths.ResolveDir（安卓/PC 通用的模组根解析）。
    /// </summary>
    public sealed class PxFrameBook
    {
        [ThreadStatic] private static int[] _colScratch;
        public readonly int W;
        public readonly int H;
        public readonly int Count;
        public readonly bool Ready;

        private const int ModeColor16 = 1;   // RGBA4444 + 16bit RLE
        private const int ModeIndex8 = 2;    // 4bit 索引 + 4bit alpha + 8bit RLE

        private readonly byte[][] _frames;   // 每帧压缩数据（按"存储帧"计，可能少于 Count）
        private readonly int[] _bx, _by, _bw, _bh;   // 每存储帧的包围盒
        private readonly ushort[] _slots;    // 播放帧 → 存储帧
        private readonly int _mode;
        private readonly bool _frameZlib;   // v2 flags bit2：每帧 RLE 再单独 zlib（真彩整段书用，常驻≈文件体积）
        // v2 flags bit3（分组 zlib 真彩）：常驻=各组压缩帧（≈文件体积）+ 当前 1 组解压缓冲；
        // inflate 摊到 1/group 帧，avg_ms 不超 B3（逐帧 zlib 每帧 0.53ms 会 1.0→1.6 超线）。
        private readonly byte[][] _groups;
        private readonly int[] _fGroup, _fOff, _fLen;
        private byte[] _grpData;
        private int _grpCur = -1;
        private int _decodedFrame = -1;
        private byte[] _decoded;             // 直通 RGBA（原画布大小，R,G,B,A 顺序）
        private byte[] _scratch;             // 包围盒解码暂存

        private PxFrameBook() { Ready = false; _slots = new ushort[0]; }

        private PxFrameBook(int w, int h, byte[][] frames, int[] bx, int[] by, int[] bw, int[] bh,
            ushort[] slots, int mode, bool pFrameZlib = false)
        {
            W = w; H = h; Count = slots.Length; _frames = frames;
            _bx = bx; _by = by; _bw = bw; _bh = bh; _slots = slots; _mode = mode;
            _frameZlib = pFrameZlib;
            Ready = frames.Length > 0 && slots.Length > 0;
        }

        private PxFrameBook(int w, int h, byte[][] groups, int[] fGroup, int[] fOff, int[] fLen,
            int[] bx, int[] by, int[] bw, int[] bh, ushort[] slots)
        {
            W = w; H = h; Count = slots.Length; _frames = null; _groups = groups;
            _fGroup = fGroup; _fOff = fOff; _fLen = fLen;
            _bx = bx; _by = by; _bw = bw; _bh = bh; _slots = slots; _mode = ModeColor16;
            Ready = groups.Length > 0 && slots.Length > 0;
        }

        // ---- 按需加载 + LRU 常驻预算 ----
        // 全量 415 条共用 8 本底座 + 403 本 kf = 418 本帧书（文件合计 ≈6.3MB），但逐本解码还要 _decoded 518KB/本，
        // 全部常驻会顶爆 B5（≤12MB）。这里按「文件字节 + 已分配解码缓冲」记账，超 9MB 就把最久未用的书淘汰
        // （正在播/刚用的最近 4 本受保护不淘汰），下次 Get 会重新按需加载。
        // 并发约定（xunit 并行集合 / 未来多线程渲染）：静态缓存表由 _cacheLock 保护；单本的解码缓冲由 _io 保护。
        // 锁序只允许 _io → _cacheLock（Decode 内 GrowWeight 取 _cacheLock）；淘汰后的 Trim 放在释放 _cacheLock 之后，
        // 不在持 _cacheLock 时去拿 _io → 不会死锁。
        private static readonly object _cacheLock = new object();
        private readonly object _io = new object();
        private static readonly Dictionary<string, PxFrameBook> Cache = new Dictionary<string, PxFrameBook>(StringComparer.Ordinal);
        private static long _useTick;
        private static long _cacheBytes;
        private const long CacheBudgetBytes = 9L * 1024 * 1024;
        private static readonly string[] _recent = new string[4];
        private static int _recentNext;
        private static string _dir;
        private static bool _dirWarned;
        // 资源缺失/损坏只警告一次（按 key 去重），避免实机刷屏；ResetCache 时清空（测试/热重载可重新触发）。
        private static readonly HashSet<string> _warned = new HashSet<string>(StringComparer.Ordinal);
        private string _srcPath;
        private int _srcBytes;
        private string _name;
        private long _lastUse;
        private long _weight;
        private bool _inCache;               // 是否仍挂在静态 Cache 里（只在 _cacheLock 下改）

        private static void MarkUsed(string pName)   // 调用方须持 _cacheLock
        {
            _useTick++;
            for (int i = 0; i < _recent.Length; i++)
                if (_recent[i] == pName) { _recent[i] = null; break; }
            _recent[_recentNext] = pName;
            _recentNext = (_recentNext + 1) % _recent.Length;
        }

        private static bool IsRecent(string pName)   // 调用方须持 _cacheLock
        {
            for (int i = 0; i < _recent.Length; i++)
                if (_recent[i] == pName) return true;
            return false;
        }

        /// <summary>调用方须持 _cacheLock：把超预算的最久未用条目摘出 Cache 并记进返回值（由调用方在锁外 Trim）。</summary>
        private static List<PxFrameBook> EvictToBudget(string pKeep)
        {
            List<PxFrameBook> victims = null;
            while (_cacheBytes > CacheBudgetBytes)
            {
                string victim = null;
                long oldest = long.MaxValue;
                foreach (var kv in Cache)
                {
                    if (kv.Key == pKeep || IsRecent(kv.Key)) continue;
                    if (kv.Value._lastUse < oldest) { oldest = kv.Value._lastUse; victim = kv.Key; }
                }
                if (victim == null) break;
                PxFrameBook vb = Cache[victim];
                _cacheBytes -= vb._weight;
                Cache.Remove(victim);
                vb._inCache = false;
                if (victims == null) victims = new List<PxFrameBook>(4);
                victims.Add(vb);
            }
            return victims;
        }

        /// <summary>LRU 淘汰时调用：丢弃当前帧解码缓冲（_frames 不动）。</summary>
        private void Trim()
        {
            lock (_io)
            {
                _decoded = null;
                _scratch = null;
                _grpData = null;
                _decodedFrame = -1;
                _grpCur = -1;
            }
        }

        /// <summary>本对象占用的常驻字节变化时同步总账（只在仍是缓存里那一本时计）。</summary>
        private void GrowWeight(int pBytes)
        {
            if (pBytes == 0) return;
            lock (_cacheLock)
            {
                _weight += pBytes;
                if (_inCache) _cacheBytes += pBytes;
            }
        }

        private static void WarnOnce(string pKey, string pMessage)
        {
            lock (_cacheLock)
            {
                if (!_warned.Add(pKey)) return;
            }
            Code.Core.DSDebug.Warning(pMessage);
        }

        /// <summary>取（并缓存）帧书；素材缺失时返回 Ready=false 的占位（调用方直接跳过绘制，首次缺失打一条 Warning）。</summary>
        public static PxFrameBook Get(string pName)
        {
            if (pName == null) pName = "";
            PxFrameBook b;
            lock (_cacheLock)
            {
                if (Cache.TryGetValue(pName, out b))
                {
                    MarkUsed(pName);
                    b._lastUse = _useTick;
                    return b;
                }
            }
            PxFrameBook nb = Load(pName);      // 文件读 + 解析放在锁外（并行测试时同本并发加载只会多读一次，入表时再查重）
            // 加载失败（目录暂未找到/文件缺失/解码失败）不写进缓存：否则一次瞬时失败会把这本书永久钉成空占位，
            // 后续即使资源就绪也不再重试（实机上表现为该技巧一直无画面）。警告仍由 WarnOnce 按名去重。
            if (!nb.Ready) return nb;
            List<PxFrameBook> victims = null;
            lock (_cacheLock)
            {
                PxFrameBook cur;
                if (Cache.TryGetValue(pName, out cur))
                {
                    MarkUsed(pName);
                    cur._lastUse = _useTick;
                    return cur;
                }
                nb._name = pName;
                nb._weight = nb._srcBytes;
                nb._inCache = true;
                Cache[pName] = nb;
                _cacheBytes += nb._weight;
                MarkUsed(pName);
                nb._lastUse = _useTick;
                victims = EvictToBudget(pName);
            }
            if (victims != null)
            {
                // 立刻放掉被淘汰书的解码缓冲（_frames 数据仍在，持有引用的调用方下次 Decode 自行重分配）；在 _cacheLock 外做
                for (int i = 0; i < victims.Count; i++) victims[i].Trim();
            }
            return nb;
        }

        /// <summary>测试/热重载用：清缓存（含缺失警告去重表）。</summary>
        public static void ResetCache()
        {
            lock (_cacheLock)
            {
                foreach (var kv in Cache) kv.Value._inCache = false;
                Cache.Clear();
                _cacheBytes = 0;
                _useTick = 0;
                _recentNext = 0;
                for (int i = 0; i < _recent.Length; i++) _recent[i] = null;
                _warned.Clear();
                _dirWarned = false;
                _dir = null;
            }
            Code.Core.ModPaths.Reset();
        }

        public static string FindDir()
        {
            if (!string.IsNullOrEmpty(_dir)) return _dir;
            lock (_cacheLock)
            {
                if (!string.IsNullOrEmpty(_dir)) return _dir;
                // 统一走 ModPaths：手机版靠这个才能找到模组内的 GameResources/fx/ytbook。
                // 找不到时不要把空串锁进缓存——留给下次重试（模组根可能稍后才可读）。
                string found = Code.Core.ModPaths.ResolveDir("GameResources", "fx", "ytbook");
                if (!string.IsNullOrEmpty(found)) { _dir = found; return _dir; }
                if (!_dirWarned)
                {
                    _dirWarned = true;
                    WarnOnce("nx-dir", "[GeneCultivation] 帧书目录未找到（GameResources/fx/ytbook）；"
                        + Code.Core.ModPaths.Diagnose() + "；依赖帧书的技巧将降级为程序自绘/无画面");
                }
                return "";
            }
        }

        private static PxFrameBook Load(string pName)
        {
            string dir = FindDir();
            if (string.IsNullOrEmpty(dir)) return new PxFrameBook();
            string path = Path.Combine(dir, pName + ".pxb");
            if (!File.Exists(path))
            {
                WarnOnce("nx-miss:" + pName, "[GeneCultivation] 帧书缺失：" + path + "（" + Code.Core.ModPaths.Diagnose()
                    + "）；依赖它的技巧将不显示特效");
                return new PxFrameBook();
            }
            byte[] all = File.ReadAllBytes(path);
            int bytes = all.Length;
            if (all.Length < 11 || all[0] != 'P' || all[1] != 'X' || all[2] != 'F' || all[3] != 'B')
            {
                WarnOnce("nx-magic:" + pName, "[GeneCultivation] 帧书解码失败（文件头/长度不符）：" + path + "，" + bytes + " 字节");
                return new PxFrameBook();
            }
            PxFrameBook book = null;
            if (all[4] == 1) book = LoadV1(all);
            else if (all[4] == 2) book = LoadV2(all);
            if (book == null || !book.Ready)
            {
                WarnOnce("nx-decode:" + pName, "[GeneCultivation] 帧书解码失败（v" + all[4] + " 结构损坏）：" + path + "，" + bytes + " 字节");
                return new PxFrameBook();
            }
            book._srcPath = path;
            book._srcBytes = bytes;
            return book;
        }

        private static PxFrameBook LoadV1(byte[] all)
        {
            int w = all[5] | (all[6] << 8);
            int h = all[7] | (all[8] << 8);
            int n = all[9] | (all[10] << 8);
            if (w <= 0 || h <= 0 || n <= 0 || n > 512) return new PxFrameBook();
            var frames = new byte[n][];
            var bx = new int[n]; var by = new int[n]; var bw = new int[n]; var bh = new int[n];
            var slots = new ushort[n];
            int p = 11;
            for (int i = 0; i < n; i++)
            {
                if (p + 4 > all.Length) return new PxFrameBook();
                int len = all[p] | (all[p + 1] << 8) | (all[p + 2] << 16) | (all[p + 3] << 24);
                p += 4;
                if (len <= 0 || p + len > all.Length) return new PxFrameBook();
                frames[i] = new byte[len];
                Buffer.BlockCopy(all, p, frames[i], 0, len);
                p += len;
                bx[i] = 0; by[i] = 0; bw[i] = w; bh[i] = h;
                slots[i] = (ushort)i;
            }
            return new PxFrameBook(w, h, frames, bx, by, bw, bh, slots, ModeColor16);
        }

        private static PxFrameBook LoadV2(byte[] all)
        {
            int flags = all[5];
            byte[] payload;
            if ((flags & 1) != 0) payload = Inflate(all, 6);
            else
            {
                payload = new byte[all.Length - 6];
                Buffer.BlockCopy(all, 6, payload, 0, payload.Length);
            }
            if (payload == null || payload.Length < 8) return new PxFrameBook();
            int w = payload[0] | (payload[1] << 8);
            int h = payload[2] | (payload[3] << 8);
            int nf = payload[4] | (payload[5] << 8);
            int ns = payload[6] | (payload[7] << 8);
            if (w <= 0 || h <= 0 || nf <= 0 || nf > 1024 || ns <= 0 || ns > 4096) return new PxFrameBook();
            int mode = (flags & 2) != 0 ? ModeColor16 : ModeIndex8;
            var slots = new ushort[ns];
            int p = 8;
            if (p + ns * 2 > payload.Length) return new PxFrameBook();
            for (int i = 0; i < ns; i++) { slots[i] = (ushort)(payload[p] | (payload[p + 1] << 8)); p += 2; }
            if ((flags & 8) != 0) return LoadV2Grouped(payload, p, w, h, nf, slots);
            var frames = new byte[nf][];
            var bx = new int[nf]; var by = new int[nf]; var bw = new int[nf]; var bh = new int[nf];
            for (int i = 0; i < nf; i++)
            {
                if (p + 12 > payload.Length) return new PxFrameBook();
                bx[i] = payload[p] | (payload[p + 1] << 8);
                by[i] = payload[p + 2] | (payload[p + 3] << 8);
                bw[i] = payload[p + 4] | (payload[p + 5] << 8);
                bh[i] = payload[p + 6] | (payload[p + 7] << 8);
                int len = payload[p + 8] | (payload[p + 9] << 8) | (payload[p + 10] << 16) | (payload[p + 11] << 24);
                p += 12;
                if (len < 0 || p + len > payload.Length) return new PxFrameBook();
                frames[i] = new byte[len];
                Buffer.BlockCopy(payload, p, frames[i], 0, len);
                p += len;
            }
            return new PxFrameBook(w, h, frames, bx, by, bw, bh, slots, mode, (flags & 4) != 0);
        }

        /// <summary>
        /// v2 分组 zlib 真彩（flags bit3）：每存储帧 (ox,oy,w,h,len_uncompressed) → group 表 → 各 group 的 zlib 流。
        /// 帧数据在 Decode 时按需解组（只留当前 1 组解压缓冲），常驻内存 ≈ 文件体积。
        /// </summary>
        private static PxFrameBook LoadV2Grouped(byte[] payload, int p, int w, int h, int nf, ushort[] slots)
        {
            var bx = new int[nf]; var by = new int[nf]; var bw = new int[nf]; var bh = new int[nf]; var fLen = new int[nf];
            for (int i = 0; i < nf; i++)
            {
                if (p + 12 > payload.Length) return new PxFrameBook();
                bx[i] = payload[p] | (payload[p + 1] << 8);
                by[i] = payload[p + 2] | (payload[p + 3] << 8);
                bw[i] = payload[p + 4] | (payload[p + 5] << 8);
                bh[i] = payload[p + 6] | (payload[p + 7] << 8);
                fLen[i] = payload[p + 8] | (payload[p + 9] << 8) | (payload[p + 10] << 16) | (payload[p + 11] << 24);
                p += 12;
            }
            if (p + 2 > payload.Length) return new PxFrameBook();
            int gc = payload[p] | (payload[p + 1] << 8); p += 2;
            if (gc <= 0 || gc > 4096) return new PxFrameBook();
            var gFirst = new int[gc]; var gCnt = new int[gc];
            for (int g = 0; g < gc; g++)
            {
                if (p + 4 > payload.Length) return new PxFrameBook();
                gFirst[g] = payload[p] | (payload[p + 1] << 8);
                gCnt[g] = payload[p + 2] | (payload[p + 3] << 8);
                p += 4;
            }
            var groups = new byte[gc][];
            for (int g = 0; g < gc; g++)
            {
                if (p + 4 > payload.Length) return new PxFrameBook();
                int clen = payload[p] | (payload[p + 1] << 8) | (payload[p + 2] << 16) | (payload[p + 3] << 24);
                p += 4;
                if (clen < 0 || p + clen > payload.Length) return new PxFrameBook();
                groups[g] = new byte[clen];
                Buffer.BlockCopy(payload, p, groups[g], 0, clen);
                p += clen;
            }
            var fGroup = new int[nf]; var fOff = new int[nf];
            for (int g = 0; g < gc; g++)
            {
                int off = 0;
                for (int k = 0; k < gCnt[g]; k++)
                {
                    int fid = gFirst[g] + k;
                    if (fid < 0 || fid >= nf) break;
                    fGroup[fid] = g; fOff[fid] = off; off += fLen[fid];
                }
            }
            return new PxFrameBook(w, h, groups, fGroup, fOff, fLen, bx, by, bw, bh, slots);
        }

        /// <summary>
        /// 吃 zlib 流：2 字节头 + 裸 deflate + 4 字节 Adler-32。DeflateStream 只认裸 deflate，按 zlib 规格把
        /// 头尾都截掉——早先把尾随 4 字节 Adler-32 也喂了进去，.NET 桌面版容忍、部分运行时（Mono/安卓）会判流损坏。
        /// </summary>
        private static byte[] Inflate(byte[] src, int pOffset)
        {
            int len = src.Length - pOffset - 6;
            if (len <= 0) return new byte[0];
            using (var ms = new MemoryStream(src, pOffset + 2, len))
            using (var ds = new DeflateStream(ms, CompressionMode.Decompress))
            using (var outMs = new MemoryStream())
            {
                var buf = new byte[81920];
                int n;
                while ((n = ds.Read(buf, 0, buf.Length)) > 0) outMs.Write(buf, 0, n);
                return outMs.ToArray();
            }
        }

        private void Decode(int pFrame)
        {
            lock (_io) { DecodeCore(pFrame); }
        }

        private void DecodeCore(int pFrame)
        {
            if (pFrame < 0) pFrame = 0;
            if (pFrame >= Count) pFrame = Count - 1;
            if (_decodedFrame == pFrame && _decoded != null) return;
            if (_decoded == null) { _decoded = new byte[W * H * 4]; GrowWeight(W * H * 4); }
            else Array.Clear(_decoded, 0, _decoded.Length);
            int fid = _slots[pFrame];
            int ox = _bx[fid], oy = _by[fid], bw = _bw[fid], bh = _bh[fid];
            int total = bw * bh;
            if (total > 0)
            {
                if (_scratch == null || _scratch.Length < total * 4)
                {
                    int oldScratch = _scratch == null ? 0 : _scratch.Length;
                    _scratch = new byte[total * 4];
                    GrowWeight(_scratch.Length - oldScratch);
                }
                byte[] data;
                int p, pEnd;
                if (_groups != null)
                {
                    int g = _fGroup[fid];
                    if (g != _grpCur || _grpData == null)
                    {
                        _grpData = InflateFrame(_groups[g]);
                        _grpCur = g;
                    }
                    data = _grpData; p = _fOff[fid]; pEnd = _fOff[fid] + _fLen[fid];
                    if (pEnd > data.Length) pEnd = data.Length;
                }
                else
                {
                    data = _frames[fid];
                    if (_frameZlib) data = InflateFrame(data);
                    p = 0; pEnd = data.Length;
                }
                if (_mode == ModeIndex8)
                {
                    int filled = 0;
                    while (filled < total && p < pEnd)
                    {
                        int ctrl = data[p++];
                        if (ctrl < 128)
                        {
                            int cnt = ctrl + 1;
                            if (p >= pEnd) break;
                            int b = data[p++];
                            PutIndex(_scratch, filled, cnt, total, b);
                            filled += Math.Min(cnt, total - filled);
                        }
                        else
                        {
                            int cnt = ctrl - 128 + 1;
                            for (int i = 0; i < cnt && filled < total; i++)
                            {
                                if (p >= pEnd) break;
                                PutIndex(_scratch, filled, 1, total, data[p++]);
                                filled++;
                            }
                        }
                    }
                }
                else
                {
                    int filled = 0;
                    while (filled < total && p < pEnd)
                    {
                        int ctrl = data[p++];
                        if (ctrl < 128)
                        {
                            int cnt = ctrl + 1;
                            if (p + 2 > pEnd) break;
                            int v = data[p] | (data[p + 1] << 8);
                            p += 2;
                            PutColor(_scratch, filled, cnt, total, v);
                            filled += Math.Min(cnt, total - filled);
                        }
                        else
                        {
                            int cnt = ctrl - 128 + 1;
                            for (int i = 0; i < cnt && filled < total; i++)
                            {
                                if (p + 2 > pEnd) break;
                                PutColor(_scratch, filled, 1, total, data[p] | (data[p + 1] << 8));
                                p += 2;
                                filled++;
                            }
                        }
                    }
                }
                for (int y = 0; y < bh; y++)
                {
                    int cy = oy + y;
                    if (cy < 0 || cy >= H) continue;
                    Buffer.BlockCopy(_scratch, y * bw * 4, _decoded, (cy * W + ox) * 4, bw * 4);
                }
            }
            _decodedFrame = pFrame;
        }

        /// <summary>单帧/分组 RLE 的 zlib 流：截掉 2 字节头与 4 字节 Adler-32 后解压；段过短返回空数组（首次报一条 Warning）。</summary>
        private byte[] InflateFrame(byte[] src)
        {
            if (src == null || src.Length <= 6)
            {
                WarnOnce("nx-inflate-len:" + _srcPath, "[GeneCultivation] 帧书帧数据损坏（zlib 段过短）：" + _srcPath + "，" + _srcBytes + " 字节");
                return new byte[0];
            }
            using (var ms = new MemoryStream(src, 2, src.Length - 6))
            using (var ds = new DeflateStream(ms, CompressionMode.Decompress))
            using (var outMs = new MemoryStream())
            {
                var buf = new byte[8192];
                int n;
                while ((n = ds.Read(buf, 0, buf.Length)) > 0) outMs.Write(buf, 0, n);
                return outMs.ToArray();
            }
        }

        private static void PutIndex(byte[] dst, int idx, int cnt, int total, int b)
        {
            int a4 = b & 15;
            int g = ((b >> 4) & 15) * 17;
            int a = a4 == 0 ? 0 : a4 * 17;
            for (int i = 0; i < cnt && idx < total; i++, idx++)
            {
                int o = idx * 4;
                dst[o] = (byte)g; dst[o + 1] = (byte)g; dst[o + 2] = (byte)g; dst[o + 3] = (byte)a;
            }
        }

        private static void PutColor(byte[] dst, int idx, int cnt, int total, int v)
        {
            int a4 = (v >> 12) & 15;
            for (int i = 0; i < cnt && idx < total; i++, idx++)
            {
                int o = idx * 4;
                if (a4 == 0) { dst[o] = 0; dst[o + 1] = 0; dst[o + 2] = 0; dst[o + 3] = 0; continue; }
                dst[o] = (byte)((v & 15) * 17);
                dst[o + 1] = (byte)(((v >> 4) & 15) * 17);
                dst[o + 2] = (byte)(((v >> 8) & 15) * 17);
                dst[o + 3] = (byte)(a4 * 17);
            }
        }

        /// <summary>
        /// 把第 frame 帧按锚点 (srcAnchorX,srcAnchorY) 贴到画布 (dstX,dstY)，可独立缩放 sx/sy 与整体透明度。
        /// 直接写入 PxPainter.Frame.Color（直通 alpha 混合），坐标一律为画布像素。
        /// </summary>
        public void Blit(PxPainter p, int pFrame, float pSrcAnchorX, float pSrcAnchorY,
            float pDstX, float pDstY, float pSx, float pSy, float pAlpha = 1f)
        {
            lock (_io) BlitCore(p, pFrame, pSrcAnchorX, pSrcAnchorY, pDstX, pDstY, pSx, pSy, pAlpha, null);
        }

        /// <summary>
        /// 带椭圆软遮罩的直通色贴图：在目标画布以 (pClipCx,pClipCy) 为心、rx/ry 为半轴，
        /// 从内圈 72% 起渐隐到边缘 0，用于复用手绘爆焰帧书时遮掉整幅画布的矩形裁切边。
        /// 仅处理直通色帧书（palette=null）；索引帧书请继续用 BlitIndexed。
        /// </summary>
        public void BlitSoftEllipse(PxPainter p, int pFrame, float pSrcAnchorX, float pSrcAnchorY,
            float pDstX, float pDstY, float pSx, float pSy, float pAlpha,
            float pClipCx, float pClipCy, float pClipRx, float pClipRy)
        {
            lock (_io) BlitCore(p, pFrame, pSrcAnchorX, pSrcAnchorY, pDstX, pDstY, pSx, pSy, pAlpha, null,
                pClipCx, pClipCy, pClipRx, pClipRy);
        }

        /// <summary>
        /// 索引帧上色贴图：帧书里存的是「该像素在其色板中的序号」（灰度 index*17），
        /// 这里按调用方给的条目色板 <paramref name="pPalette"/> 现查现上色。
        /// 共享手绘火元素图集走这条路：图集只存一份，颜色随条目色板走，
        /// 因此 450 条各不相同的色板不需要各烘一套素材（包体增量与条目数无关）。
        /// </summary>
        public void BlitIndexed(PxPainter p, int pFrame, float pSrcAnchorX, float pSrcAnchorY,
            float pDstX, float pDstY, float pSx, float pSy, uint[] pPalette, float pAlpha = 1f)
        {
            if (pPalette == null || pPalette.Length == 0) return;
            lock (_io) BlitCore(p, pFrame, pSrcAnchorX, pSrcAnchorY, pDstX, pDstY, pSx, pSy, pAlpha, pPalette);
        }

        /// <summary>
        /// 贴图核心：palette 为 null 时按帧书里的直通颜色画（素材帧书），
        /// 否则把像素的色板序号经 palette 查成实际颜色（索引帧书）。
        /// </summary>
        private void BlitCore(PxPainter p, int pFrame, float pSrcAnchorX, float pSrcAnchorY,
            float pDstX, float pDstY, float pSx, float pSy, float pAlpha, uint[] palette,
            float pClipCx = -1f, float pClipCy = 0f, float pClipRx = 0f, float pClipRy = 0f)
        {
            if (!Ready || p == null || pSx <= 0.001f || pSy <= 0.001f) return;
            float alphaMul = pAlpha * p.Fade;
            if (alphaMul <= 0.004f) return;
            bool clipOn = pClipRx > 0.001f && pClipRy > 0.001f;
            Decode(pFrame);
            PxFrame f = p.Frame;
            uint[] dst = f.Color;
            int fw = f.W, fh = f.H;
            float ax = pSx, ay = pSy;
            float x0 = pDstX - pSrcAnchorX * ax, x1 = pDstX + (W - pSrcAnchorX) * ax;
            float y0 = pDstY - pSrcAnchorY * ay, y1 = pDstY + (H - pSrcAnchorY) * ay;
            if (x1 < x0) { float t = x0; x0 = x1; x1 = t; }
            if (y1 < y0) { float t = y0; y0 = y1; y1 = t; }
            int dx0 = Math.Max(0, (int)Math.Floor(x0));
            int dx1 = Math.Min(fw - 1, (int)Math.Ceiling(x1));
            int dy0 = Math.Max(0, (int)Math.Floor(y0));
            int dy1 = Math.Min(fh - 1, (int)Math.Ceiling(y1));
            if (dx1 < dx0 || dy1 < dy0) return;
            float invX = 1f / ax, invY = 1f / ay;
            int palN = palette == null ? 0 : palette.Length;
            // 列→源字节偏移表（列偏移预计算，内层循环不做浮点乘除）：
            // ix 只与 dx 有关，先算一次列映射，内层循环不再逐像素做浮点乘法 + floor。
            int cols = dx1 - dx0 + 1;
            int[] colOff = _colScratch;
            if (colOff == null || colOff.Length < cols)
            {
                colOff = new int[Math.Max(cols, 512)];
                _colScratch = colOff;
            }
            for (int c = 0; c < cols; c++)
            {
                float u = pSrcAnchorX + ((dx0 + c + 0.5f) - pDstX) * invX;
                int ix = (int)Math.Floor(u);
                colOff[c] = (ix < 0 || ix >= W) ? -1 : ix * 4;
            }
            bool opaqueAll = alphaMul >= 0.999f && !clipOn;
            if (palN == 0)
            {
                // 直通色帧书（真彩整段动画）：不查色板；整像素不透明且全局 alpha=1 时走直写快路径。
                for (int dy = dy0; dy <= dy1; dy++)
                {
                    float v = pSrcAnchorY + ((dy + 0.5f) - pDstY) * invY;
                    int iy = (int)Math.Floor(v);
                    if (iy < 0 || iy >= H) continue;
                    float ryNorm = 0f;
                    float edgeY = 1f;
                    if (clipOn)
                    {
                        float cyy = (dy + 0.5f - pClipCy) / pClipRy;
                        ryNorm = cyy * cyy;
                        if (ryNorm >= 1f) continue;
                    }
                    int rowBase = iy * W * 4;
                    int dstRow = dy * fw + dx0;
                    for (int c = 0; c < cols; c++)
                    {
                        int coff = colOff[c];
                        if (coff < 0) continue;
                        int so = rowBase + coff;
                        int sa = _decoded[so + 3];
                        if (sa == 0) continue;
                        if (clipOn)
                        {
                            float cxx = (dx0 + c + 0.5f - pClipCx) / pClipRx;
                            float md = cxx * cxx + ryNorm;
                            if (md >= 1f) continue;
                            float t = (1f - md) * (1f / 0.28f);
                            edgeY = t >= 1f ? 1f : (t <= 0f ? 0f : t * t * (3f - 2f * t));
                            if (edgeY <= 0.004f) continue;
                        }
                        int di = dstRow + c;
                        int sr = _decoded[so], sg = _decoded[so + 1], sb = _decoded[so + 2];
                        if (sa == 255 && opaqueAll)
                        {
                            dst[di] = 0xFF000000u | ((uint)sb << 16) | ((uint)sg << 8) | (uint)sr;
                            continue;
                        }
                        float a = sa * (1f / 255f) * alphaMul * (clipOn ? edgeY : 1f);
                        if (a <= 0.004f) continue;
                        uint d = dst[di];
                        int da = (int)(d >> 24);
                        if (da == 0)
                        {
                            dst[di] = ((uint)(a * 255f + 0.5f) << 24) | ((uint)sb << 16) | ((uint)sg << 8) | (uint)sr;
                            continue;
                        }
                        float daf = da * (1f / 255f);
                        float oa = a + daf * (1f - a);
                        float k = oa <= 0f ? 0f : a / oa;
                        int r = (int)(sr * k + (int)(d & 255u) * (1f - k));
                        int g = (int)(sg * k + (int)((d >> 8) & 255u) * (1f - k));
                        int b = (int)(sb * k + (int)((d >> 16) & 255u) * (1f - k));
                        if (r > 255) r = 255;
                        if (g > 255) g = 255;
                        if (b > 255) b = 255;
                        dst[di] = ((uint)(oa * 255f + 0.5f) << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
                    }
                }
            }
            else
            {
                // 索引帧书：R 通道存色板序号（/17），按调用方色板现查现上色。
                int palMax = palN - 1;
                for (int dy = dy0; dy <= dy1; dy++)
                {
                    float v = pSrcAnchorY + ((dy + 0.5f) - pDstY) * invY;
                    int iy = (int)Math.Floor(v);
                    if (iy < 0 || iy >= H) continue;
                    int rowBase = iy * W * 4;
                    int dstRow = dy * fw + dx0;
                    for (int c = 0; c < cols; c++)
                    {
                        int coff = colOff[c];
                        if (coff < 0) continue;
                        int so = rowBase + coff;
                        int sa = _decoded[so + 3];
                        if (sa == 0) continue;
                        int pi = _decoded[so] / 17;
                        if (pi < 0) pi = 0;
                        if (pi > palMax) pi = palMax;
                        uint c2 = palette[pi];
                        int sr = (int)(c2 & 255u), sg = (int)((c2 >> 8) & 255u), sb = (int)((c2 >> 16) & 255u);
                        int di = dstRow + c;
                        if (sa == 255 && opaqueAll)
                        {
                            dst[di] = 0xFF000000u | ((uint)sb << 16) | ((uint)sg << 8) | (uint)sr;
                            continue;
                        }
                        float a = sa * (1f / 255f) * alphaMul;
                        if (a <= 0.004f) continue;
                        uint d = dst[di];
                        int da = (int)(d >> 24);
                        if (da == 0)
                        {
                            dst[di] = ((uint)(a * 255f + 0.5f) << 24) | ((uint)sb << 16) | ((uint)sg << 8) | (uint)sr;
                            continue;
                        }
                        float daf = da * (1f / 255f);
                        float oa = a + daf * (1f - a);
                        float k = oa <= 0f ? 0f : a / oa;
                        int r = (int)(sr * k + (int)(d & 255u) * (1f - k));
                        int g = (int)(sg * k + (int)((d >> 8) & 255u) * (1f - k));
                        int b = (int)(sb * k + (int)((d >> 16) & 255u) * (1f - k));
                        if (r > 255) r = 255;
                        if (g > 255) g = 255;
                        if (b > 255) b = 255;
                        dst[di] = ((uint)(oa * 255f + 0.5f) << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
                    }
                }
            }
        }
    }
}
