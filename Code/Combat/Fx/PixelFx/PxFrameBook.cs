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
    /// 目录查找：从程序根/当前目录/程序集目录逐级向上找 GameResources/fx/ytbook。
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

        private static readonly Dictionary<string, PxFrameBook> Cache = new Dictionary<string, PxFrameBook>(StringComparer.Ordinal);
        private static string _dir;

        /// <summary>取（并缓存）帧书；素材缺失时返回 Ready=false 的占位（调用方走旧程序版回退）。</summary>
        public static PxFrameBook Get(string pName)
        {
            PxFrameBook b;
            if (Cache.TryGetValue(pName, out b)) return b;
            b = Load(pName);
            Cache[pName] = b;
            return b;
        }

        /// <summary>测试/热重载用：清缓存。</summary>
        public static void ResetCache()
        {
            Cache.Clear();
            _dir = null;
        }

        public static string FindDir()
        {
            if (_dir != null) return _dir;
            string rel = Path.Combine("GameResources", "fx", "ytbook");
            var roots = new List<string>();
            try { roots.Add(AppContext.BaseDirectory); } catch (Exception) { }
            try { roots.Add(Directory.GetCurrentDirectory()); } catch (Exception) { }
            try
            {
                string loc = typeof(PxFrameBook).Assembly.Location;
                if (!string.IsNullOrEmpty(loc)) roots.Add(Path.GetDirectoryName(loc));
            }
            catch (Exception) { }
            for (int r = 0; r < roots.Count; r++)
            {
                string d = roots[r];
                for (int up = 0; up < 10 && !string.IsNullOrEmpty(d); up++)
                {
                    string cand = Path.Combine(d, rel);
                    if (Directory.Exists(cand)) { _dir = cand; return _dir; }
                    DirectoryInfo par = null;
                    try { par = Directory.GetParent(d); } catch (Exception) { }
                    if (par == null) break;
                    d = par.FullName;
                }
            }
            _dir = "";
            return _dir;
        }

        private static PxFrameBook Load(string pName)
        {
            try
            {
                string dir = FindDir();
                if (string.IsNullOrEmpty(dir)) return new PxFrameBook();
                string path = Path.Combine(dir, pName + ".pxb");
                if (!File.Exists(path)) return new PxFrameBook();
                byte[] all = File.ReadAllBytes(path);
                if (all.Length < 11 || all[0] != 'P' || all[1] != 'X' || all[2] != 'F' || all[3] != 'B')
                    return new PxFrameBook();
                if (all[4] == 1) return LoadV1(all);
                if (all[4] == 2) return LoadV2(all);
                return new PxFrameBook();
            }
            catch (Exception)
            {
                return new PxFrameBook();
            }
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

        /// <summary>吃 zlib 流（跳过 2 字节 zlib 头，DeflateStream 只认裸 deflate）。</summary>
        private static byte[] Inflate(byte[] src, int pOffset)
        {
            using (var ms = new MemoryStream(src, pOffset + 2, src.Length - pOffset - 2))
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
            if (pFrame < 0) pFrame = 0;
            if (pFrame >= Count) pFrame = Count - 1;
            if (_decodedFrame == pFrame && _decoded != null) return;
            if (_decoded == null) _decoded = new byte[W * H * 4];
            else Array.Clear(_decoded, 0, _decoded.Length);
            int fid = _slots[pFrame];
            int ox = _bx[fid], oy = _by[fid], bw = _bw[fid], bh = _bh[fid];
            int total = bw * bh;
            if (total > 0)
            {
                if (_scratch == null || _scratch.Length < total * 4) _scratch = new byte[total * 4];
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

        /// <summary>单帧 RLE 的 zlib 流（跳过 2 字节 zlib 头）→ 解压出 RLE 字节；坏数据返回空数组（该帧画空）。</summary>
        private static byte[] InflateFrame(byte[] src)
        {
            if (src == null || src.Length <= 2) return new byte[0];
            try
            {
                using (var ms = new MemoryStream(src, 2, src.Length - 2))
                using (var ds = new DeflateStream(ms, CompressionMode.Decompress))
                using (var outMs = new MemoryStream())
                {
                    var buf = new byte[8192];
                    int n;
                    while ((n = ds.Read(buf, 0, buf.Length)) > 0) outMs.Write(buf, 0, n);
                    return outMs.ToArray();
                }
            }
            catch (Exception)
            {
                return new byte[0];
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
            BlitCore(p, pFrame, pSrcAnchorX, pSrcAnchorY, pDstX, pDstY, pSx, pSy, pAlpha, null);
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
            BlitCore(p, pFrame, pSrcAnchorX, pSrcAnchorY, pDstX, pDstY, pSx, pSy, pAlpha, pPalette);
        }

        /// <summary>
        /// 贴图核心：palette 为 null 时按帧书里的直通颜色画（素材帧书），
        /// 否则把像素的色板序号经 palette 查成实际颜色（索引帧书）。
        /// </summary>
        private void BlitCore(PxPainter p, int pFrame, float pSrcAnchorX, float pSrcAnchorY,
            float pDstX, float pDstY, float pSx, float pSy, float pAlpha, uint[] palette)
        {
            if (!Ready || p == null || pSx <= 0.001f || pSy <= 0.001f) return;
            float alphaMul = pAlpha * p.Fade;
            if (alphaMul <= 0.004f) return;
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
            // 列→源字节偏移表（与 PxSheetAtlas.BlitIndexed 同款优化、同一套公式）：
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
            bool opaqueAll = alphaMul >= 0.999f;
            if (palN == 0)
            {
                // 直通色帧书（真彩整段动画）：不查色板；整像素不透明且全局 alpha=1 时走直写快路径。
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
                        int di = dstRow + c;
                        int sr = _decoded[so], sg = _decoded[so + 1], sb = _decoded[so + 2];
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
