using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 共享火元素图集的 **spritesheet 后端**：整张图解码一次常驻，之后按矩形取像素。
    ///
    /// 与 <see cref="PxFrameBook"/> 的关系：两者产出完全一样的像素（tests 里逐像素断言），
    /// 只是存取方式不同——
    ///   .pxb：每帧 16bit RLE，用哪帧解哪帧（适合 480×270×96 的专属长序列，整张解码要几十 MB）；
    ///   sheet：47 帧拼一张 2000×1360 的灰度+alpha PNG，解码一次 5.2MB 常驻，之后取帧零解码。
    /// 索引染色通路不变：灰度通道存"色板第几阶"，运行时按条目色板现查现上色。
    ///
    /// 目录：GameResources/fx/atlas/{fx_atlas.json, fx_atlas_*.png}
    /// </summary>
    public static class PxSheetAtlas
    {
        /// <summary>关掉后一律走 .pxb（对照/回退/基准测试用）。</summary>
        public static bool Enabled = true;

        public sealed class Unit
        {
            public float Ax, Ay;
            public int W, H;
            public int Count;
            public int[] Sheet, Fx, Fy;
        }

        private static Dictionary<string, Unit> _units;
        private static byte[][] _sheets;
        private static int[] _sheetW, _sheetH;
        private static bool _tried;
        private static int _sheetBytes;
        [ThreadStatic] private static int[] _colScratch;

        /// <summary>常驻像素缓冲字节数（基准测试报内存用）。</summary>
        public static int ResidentBytes { get { EnsureLoaded(); return _sheetBytes; } }

        public static int SheetCount { get { EnsureLoaded(); return _sheets == null ? 0 : _sheets.Length; } }

        public static void ResetCache()
        {
            _units = null;
            _sheets = null;
            _sheetW = null;
            _sheetH = null;
            _tried = false;
            _sheetBytes = 0;
        }

        public static string FindDir()
        {
            string rel = Path.Combine(Path.Combine(Path.Combine("GameResources", "fx"), "atlas"));
            var roots = new List<string>();
            try { roots.Add(AppContext.BaseDirectory); } catch (Exception) { }
            try { roots.Add(Directory.GetCurrentDirectory()); } catch (Exception) { }
            try
            {
                string loc = typeof(PxSheetAtlas).Assembly.Location;
                if (!string.IsNullOrEmpty(loc)) roots.Add(Path.GetDirectoryName(loc));
            }
            catch (Exception) { }
            for (int r = 0; r < roots.Count; r++)
            {
                string d = roots[r];
                for (int up = 0; up < 10 && !string.IsNullOrEmpty(d); up++)
                {
                    string cand = Path.Combine(d, rel);
                    if (Directory.Exists(cand)) return cand;
                    DirectoryInfo par = null;
                    try { par = Directory.GetParent(d); } catch (Exception) { }
                    if (par == null) break;
                    d = par.FullName;
                }
            }
            return "";
        }

        private static void EnsureLoaded()
        {
            if (_tried) return;
            _tried = true;
            _units = new Dictionary<string, Unit>(StringComparer.Ordinal);
            try
            {
                string dir = FindDir();
                if (string.IsNullOrEmpty(dir)) return;
                string mpath = Path.Combine(dir, "fx_atlas.json");
                if (!File.Exists(mpath)) return;
                object root = MiniJson.Parse(File.ReadAllText(mpath, Encoding.UTF8));
                var map = root as Dictionary<string, object>;
                if (map == null) return;
                var sheets = map["sheets"] as List<object>;
                if (sheets == null || sheets.Count == 0) return;
                _sheets = new byte[sheets.Count][];
                _sheetW = new int[sheets.Count];
                _sheetH = new int[sheets.Count];
                for (int i = 0; i < sheets.Count; i++)
                {
                    var sm = sheets[i] as Dictionary<string, object>;
                    string file = (string)sm["file"];
                    PxPng.Image img = PxPng.Decode(Path.Combine(dir, file));
                    _sheets[i] = img.Data;
                    _sheetW[i] = img.W;
                    _sheetH[i] = img.H;
                    _sheetBytes += img.Data.Length;
                }
                var units = map["units"] as Dictionary<string, object>;
                if (units == null) return;
                foreach (var kv in units)
                {
                    var um = kv.Value as Dictionary<string, object>;
                    if (um == null) continue;
                    var u = new Unit();
                    var anchor = um["anchor"] as List<object>;
                    if (anchor != null && anchor.Count >= 2)
                    {
                        u.Ax = (float)Convert.ToDouble(anchor[0], CultureInfo.InvariantCulture);
                        u.Ay = (float)Convert.ToDouble(anchor[1], CultureInfo.InvariantCulture);
                    }
                    u.W = (int)Convert.ToInt32(um["w"], CultureInfo.InvariantCulture);
                    u.H = (int)Convert.ToInt32(um["h"], CultureInfo.InvariantCulture);
                    var fr = um["frames"] as List<object>;
                    if (fr == null || fr.Count == 0) continue;
                    u.Count = fr.Count;
                    u.Sheet = new int[fr.Count];
                    u.Fx = new int[fr.Count];
                    u.Fy = new int[fr.Count];
                    for (int i = 0; i < fr.Count; i++)
                    {
                        var fm = fr[i] as Dictionary<string, object>;
                        u.Sheet[i] = (int)Convert.ToInt32(fm["s"], CultureInfo.InvariantCulture);
                        u.Fx[i] = (int)Convert.ToInt32(fm["x"], CultureInfo.InvariantCulture);
                        u.Fy[i] = (int)Convert.ToInt32(fm["y"], CultureInfo.InvariantCulture);
                    }
                    _units[kv.Key] = u;
                }
            }
            catch (Exception)
            {
                _units = new Dictionary<string, Unit>(StringComparer.Ordinal);
                _sheets = null;
            }
        }

        public static Unit Get(string pName)
        {
            if (!Enabled) return null;
            EnsureLoaded();
            Unit u;
            return _units != null && _units.TryGetValue(pName, out u) ? u : null;
        }

        public static bool Ready(string pName)
        {
            Unit u = Get(pName);
            return u != null && u.Count > 0;
        }

        public static int FrameCount(string pName)
        {
            Unit u = Get(pName);
            return u == null ? 0 : u.Count;
        }

        /// <summary>按帧占比取帧号（与 PxFrameBook 的取帧规则一致）。</summary>
        public static int FrameAt(string pName, float pU)
        {
            Unit u = Get(pName);
            if (u == null || u.Count <= 0) return 0;
            int i = (int)Math.Floor(pU * u.Count);
            if (i < 0) i = 0;
            if (i > u.Count - 1) i = u.Count - 1;
            return i;
        }

        /// <summary>
        /// 按矩形从 sheet 取帧、按锚点贴到画布，索引用调用方色板现查现上色。
        /// 采样与混合公式与 PxFrameBook.BlitCore 完全一致（同一套最近邻 + alpha 混合），
        /// 因此两条后端出图逐像素相同。
        /// </summary>
        public static void BlitIndexed(PxPainter p, string pName, int pFrame,
            float pAnchorX, float pAnchorY, float pDstX, float pDstY,
            float pSx, float pSy, uint[] pPalette, float pAlpha)
        {
            Unit u = Get(pName);
            if (u == null || pPalette == null || pPalette.Length == 0) return;
            if (p == null || pSx <= 0.001f || pSy <= 0.001f) return;
            int f = pFrame;
            if (f < 0) f = 0;
            if (f > u.Count - 1) f = u.Count - 1;
            byte[] sheet = _sheets[u.Sheet[f]];
            if (sheet == null) return;
            int sw = _sheetW[u.Sheet[f]];
            int ox = u.Fx[f];
            int oy = u.Fy[f];
            int W = u.W, H = u.H;

            float alphaMul = pAlpha * p.Fade;
            if (alphaMul <= 0.004f) return;
            PxFrame fr = p.Frame;
            uint[] dst = fr.Color;
            int fw = fr.W, fh = fr.H;
            float invX = 1f / pSx, invY = 1f / pSy;
            float x0 = pDstX - pAnchorX * pSx, x1 = pDstX + (W - pAnchorX) * pSx;
            float y0 = pDstY - pAnchorY * pSy, y1 = pDstY + (H - pAnchorY) * pSy;
            if (x1 < x0) { float t = x0; x0 = x1; x1 = t; }
            if (y1 < y0) { float t = y0; y0 = y1; y1 = t; }
            int dx0 = Math.Max(0, (int)Math.Floor(x0));
            int dx1 = Math.Min(fw - 1, (int)Math.Ceiling(x1));
            int dy0 = Math.Max(0, (int)Math.Floor(y0));
            int dy1 = Math.Min(fh - 1, (int)Math.Ceiling(y1));
            if (dx1 < dx0 || dy1 < dy0) return;
            int palN = pPalette.Length;
            // 列→源字节偏移表：ix 只与 dx 有关（每帧外框一样，只是行在变），先算一次列映射，
            // 内层循环不再逐像素做浮点乘法 + floor（大图元 400×300 时省下 99% 的取列运算；
            // 公式与逐像素直算逐位相同，保证与 PxFrameBook 后端逐像素一致）。
            int cols = dx1 - dx0 + 1;
            int[] colOff = _colScratch;
            if (colOff == null || colOff.Length < cols)
            {
                colOff = new int[Math.Max(cols, 512)];
                _colScratch = colOff;
            }
            for (int c = 0; c < cols; c++)
            {
                float uu = pAnchorX + ((dx0 + c + 0.5f) - pDstX) * invX;
                int ix = (int)Math.Floor(uu);
                colOff[c] = (ix < 0 || ix >= W) ? -1 : (ox + ix) * 2;
            }
            for (int dy = dy0; dy <= dy1; dy++)
            {
                float v = pAnchorY + ((dy + 0.5f) - pDstY) * invY;
                int iy = (int)Math.Floor(v);
                if (iy < 0 || iy >= H) continue;
                int srcRow = (oy + iy) * sw * 2;
                int dstRow = dy * fw + dx0;
                for (int c = 0; c < cols; c++)
                {
                    int coff = colOff[c];
                    if (coff < 0) continue;
                    int so = srcRow + coff;
                    int sa = sheet[so + 1];
                    if (sa == 0) continue;
                    float a = sa * (1f / 255f) * alphaMul;
                    if (a <= 0.004f) continue;
                    int pi = sheet[so] / 17;
                    if (pi < 0) pi = 0;
                    if (pi > palN - 1) pi = palN - 1;
                    uint c2 = pPalette[pi];
                    int sr = (int)(c2 & 255u), sg = (int)((c2 >> 8) & 255u), sb = (int)((c2 >> 16) & 255u);
                    int di = dstRow + c;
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

    /// <summary>
    /// 只够读本图集 manifest 的极简 JSON 解析器（对象/数组/字符串/数字/字面量）。
    /// 不引 Newtonsoft：图集 manifest 是我们自己产出的定结构文件，用不着通用解析器。
    /// </summary>
    internal static class MiniJson
    {
        public static object Parse(string pText)
        {
            int i = 0;
            object v = ParseValue(pText, ref i);
            return v;
        }

        private static void Ws(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\n' || s[i] == '\r' || s[i] == '\t')) i++;
        }

        private static object ParseValue(string s, ref int i)
        {
            Ws(s, ref i);
            if (i >= s.Length) return null;
            char c = s[i];
            if (c == '{') return ParseObject(s, ref i);
            if (c == '[') return ParseArray(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't') { i += 4; return true; }
            if (c == 'f') { i += 5; return false; }
            if (c == 'n') { i += 4; return null; }
            return ParseNumber(s, ref i);
        }

        private static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            i++;   // {
            while (i < s.Length)
            {
                Ws(s, ref i);
                if (i < s.Length && s[i] == '}') { i++; break; }
                string k = ParseString(s, ref i);
                Ws(s, ref i);
                if (i < s.Length && s[i] == ':') i++;
                d[k] = ParseValue(s, ref i);
                Ws(s, ref i);
                if (i < s.Length && s[i] == ',') { i++; continue; }
                if (i < s.Length && s[i] == '}') { i++; break; }
            }
            return d;
        }

        private static List<object> ParseArray(string s, ref int i)
        {
            var list = new List<object>();
            i++;   // [
            while (i < s.Length)
            {
                Ws(s, ref i);
                if (i < s.Length && s[i] == ']') { i++; break; }
                list.Add(ParseValue(s, ref i));
                Ws(s, ref i);
                if (i < s.Length && s[i] == ',') { i++; continue; }
                if (i < s.Length && s[i] == ']') { i++; break; }
            }
            return list;
        }

        private static string ParseString(string s, ref int i)
        {
            var sb = new StringBuilder();
            if (i < s.Length && s[i] == '"') i++;
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\' && i < s.Length)
                {
                    char e = s[i++];
                    if (e == 'n') sb.Append('\n');
                    else if (e == 't') sb.Append('\t');
                    else if (e == 'r') sb.Append('\r');
                    else if (e == 'u' && i + 4 <= s.Length)
                    {
                        sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16));
                        i += 4;
                    }
                    else sb.Append(e);
                    continue;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static double ParseNumber(string s, ref int i)
        {
            int st = i;
            while (i < s.Length && ("+-0123456789.eE".IndexOf(s[i]) >= 0)) i++;
            double v;
            double.TryParse(s.Substring(st, i - st), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
            return v;
        }
    }
}
