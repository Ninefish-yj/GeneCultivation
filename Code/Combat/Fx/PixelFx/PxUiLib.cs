using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// UI 分类共用件（上游 src/fx/ui/_lib.js 与 core/font.js 的移植）：
    /// 两套等宽/比例像素字（mini 3×5、big 5×7）、带倒角/描边/投影/扫光的整词绘制 drawWord、
    /// HUD 底板 panel、整像素衰减抖动 shake、13×12 心形点阵与五角星顶点表。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxUiLib
    {
        // ---- 字模（逐字抄自上游 core/font.js，trim 到有墨列，比例排版） ----

        private sealed class FontTable
        {
            public int H, Space, Gap;
            public readonly Dictionary<char, UiGlyph> Glyphs = new Dictionary<char, UiGlyph>();
        }

        private static readonly Dictionary<string, FontTable> Fonts = BuildFonts();

        private static FontTable Mini()
        {
            var t = new FontTable { H = 5, Space = 2, Gap = 1 };
            Add(t, "A", ".#.|#.#|###|#.#|#.#"); Add(t, "B", "##.|#.#|##.|#.#|##.");
            Add(t, "C", ".##|#..|#..|#..|.##"); Add(t, "D", "##.|#.#|#.#|#.#|##.");
            Add(t, "E", "###|#..|##.|#..|###"); Add(t, "F", "###|#..|##.|#..|#..");
            Add(t, "G", ".##|#..|#.#|#.#|.##"); Add(t, "H", "#.#|#.#|###|#.#|#.#");
            Add(t, "I", "###|.#.|.#.|.#.|###"); Add(t, "J", "..#|..#|..#|#.#|.#.");
            Add(t, "K", "#.#|#.#|##.|#.#|#.#"); Add(t, "L", "#..|#..|#..|#..|###");
            Add(t, "M", "#.#|###|###|#.#|#.#"); Add(t, "N", "##.|#.#|#.#|#.#|#.#");
            Add(t, "O", ".#.|#.#|#.#|#.#|.#."); Add(t, "P", "##.|#.#|##.|#..|#..");
            Add(t, "Q", ".#.|#.#|#.#|##.|.##"); Add(t, "R", "##.|#.#|##.|#.#|#.#");
            Add(t, "S", ".##|#..|.#.|..#|##."); Add(t, "T", "###|.#.|.#.|.#.|.#.");
            Add(t, "U", "#.#|#.#|#.#|#.#|###"); Add(t, "V", "#.#|#.#|#.#|#.#|.#.");
            Add(t, "W", "#.#|#.#|###|###|#.#"); Add(t, "X", "#.#|#.#|.#.|#.#|#.#");
            Add(t, "Y", "#.#|#.#|.#.|.#.|.#."); Add(t, "Z", "###|..#|.#.|#..|###");
            Add(t, "0", "###|#.#|#.#|#.#|###"); Add(t, "1", ".#.|##.|.#.|.#.|###");
            Add(t, "2", "##.|..#|.#.|#..|###"); Add(t, "3", "##.|..#|.#.|..#|##.");
            Add(t, "4", "#.#|#.#|###|..#|..#"); Add(t, "5", "###|#..|##.|..#|##.");
            Add(t, "6", ".##|#..|###|#.#|###"); Add(t, "7", "###|..#|.#.|.#.|.#.");
            Add(t, "8", "###|#.#|###|#.#|###"); Add(t, "9", "###|#.#|###|..#|##.");
            Add(t, "+", "...|.#.|###|.#.|..."); Add(t, "-", "...|...|###|...|...");
            Add(t, "!", "#|#|#|.|#"); Add(t, "?", "##.|..#|.#.|...|.#.");
            Add(t, ".", ".|.|.|.|#"); Add(t, ",", "..|..|..|.#|#."); Add(t, ":", ".|#|.|#|.");
            Add(t, "/", "..#|..#|.#.|#..|#.."); Add(t, "%", "#.#|..#|.#.|#..|#.#");
            Add(t, "x", "...|#.#|.#.|#.#|..."); Add(t, "*", "#.#|.#.|#.#|...|...");
            Add(t, "'", "#|#|.|.|."); Add(t, "(", ".#|#.|#.|#.|.#"); Add(t, ")", "#.|.#|.#|.#|#.");
            Add(t, "<", "..#|.#.|#..|.#.|..#"); Add(t, ">", "#..|.#.|..#|.#.|#..");
            Add(t, "=", "...|###|...|###|..."); Add(t, "_", "...|...|...|...|###");
            Add(t, "#", "#.#|###|#.#|###|#.#");
            return t;
        }

        private static FontTable Big()
        {
            var t = new FontTable { H = 7, Space = 3, Gap = 1 };
            Add(t, "A", ".###.|#...#|#...#|#####|#...#|#...#|#...#"); Add(t, "B", "####.|#...#|#...#|####.|#...#|#...#|####.");
            Add(t, "C", ".###.|#...#|#....|#....|#....|#...#|.###."); Add(t, "D", "####.|#...#|#...#|#...#|#...#|#...#|####.");
            Add(t, "E", "#####|#....|#....|####.|#....|#....|#####"); Add(t, "F", "#####|#....|#....|####.|#....|#....|#....");
            Add(t, "G", ".###.|#...#|#....|#.###|#...#|#...#|.####"); Add(t, "H", "#...#|#...#|#...#|#####|#...#|#...#|#...#");
            Add(t, "I", "###|.#.|.#.|.#.|.#.|.#.|###"); Add(t, "J", "..###|...#.|...#.|...#.|...#.|#..#.|.##..");
            Add(t, "K", "#...#|#..#.|#.#..|##...|#.#..|#..#.|#...#"); Add(t, "L", "#....|#....|#....|#....|#....|#....|#####");
            Add(t, "M", "#...#|##.##|#.#.#|#.#.#|#...#|#...#|#...#"); Add(t, "N", "#...#|#...#|##..#|#.#.#|#..##|#...#|#...#");
            Add(t, "O", ".###.|#...#|#...#|#...#|#...#|#...#|.###."); Add(t, "P", "####.|#...#|#...#|####.|#....|#....|#....");
            Add(t, "Q", ".###.|#...#|#...#|#...#|#.#.#|#..#.|.##.#"); Add(t, "R", "####.|#...#|#...#|####.|#.#..|#..#.|#...#");
            Add(t, "S", ".####|#....|#....|.###.|....#|....#|####."); Add(t, "T", "#####|..#..|..#..|..#..|..#..|..#..|..#..");
            Add(t, "U", "#...#|#...#|#...#|#...#|#...#|#...#|.###."); Add(t, "V", "#...#|#...#|#...#|#...#|#...#|.#.#.|..#..");
            Add(t, "W", "#...#|#...#|#...#|#.#.#|#.#.#|#.#.#|.#.#."); Add(t, "X", "#...#|#...#|.#.#.|..#..|.#.#.|#...#|#...#");
            Add(t, "Y", "#...#|#...#|.#.#.|..#..|..#..|..#..|..#.."); Add(t, "Z", "#####|....#|...#.|..#..|.#...|#....|#####");
            Add(t, "0", ".###.|#...#|#..##|#.#.#|##..#|#...#|.###."); Add(t, "1", ".#.|##.|.#.|.#.|.#.|.#.|###");
            Add(t, "2", ".###.|#...#|....#|...#.|..#..|.#...|#####"); Add(t, "3", "#####|...#.|..#..|...#.|....#|#...#|.###.");
            Add(t, "4", "...#.|..##.|.#.#.|#..#.|#####|...#.|...#."); Add(t, "5", "#####|#....|####.|....#|....#|#...#|.###.");
            Add(t, "6", "..##.|.#...|#....|####.|#...#|#...#|.###."); Add(t, "7", "#####|....#|...#.|..#..|.#...|.#...|.#...");
            Add(t, "8", ".###.|#...#|#...#|.###.|#...#|#...#|.###."); Add(t, "9", ".###.|#...#|#...#|.####|....#|...#.|.##..");
            Add(t, "!", "#|#|#|#|#|.|#"); Add(t, "?", ".###.|#...#|....#|...#.|..#..|.....|..#..");
            Add(t, "+", ".....|..#..|..#..|#####|..#..|..#..|....."); Add(t, "-", "....|....|....|####|....|....|....");
            Add(t, ".", ".|.|.|.|.|.|#"); Add(t, ",", "..|..|..|..|..|.#|#."); Add(t, ":", ".|.|#|.|.|#|.");
            Add(t, "/", "....#|....#|...#.|..#..|.#...|#....|#...."); Add(t, "%", "##...|##..#|...#.|..#..|.#...|#..##|...##");
            Add(t, "x", ".....|.....|#...#|.#.#.|..#..|.#.#.|#...#"); Add(t, "*", ".....|..#..|#.#.#|.###.|#.#.#|..#..|.....");
            Add(t, "'", "#|#|.|.|.|.|."); Add(t, "<", "...#|..#.|.#..|#...|.#..|..#.|...#");
            Add(t, ">", "#...|.#..|..#.|...#|..#.|.#..|#..."); Add(t, "=", "....|....|####|....|####|....|....");
            Add(t, "(", "..#|.#.|#..|#..|#..|.#.|..#"); Add(t, ")", "#..|.#.|..#|..#|..#|.#.|#..");
            Add(t, "#", ".#.#.|.#.#.|#####|.#.#.|#####|.#.#.|.#.#.");
            return t;
        }

        private static void Add(FontTable t, string c, string src)
        {
            t.Glyphs[c[0]] = Parse(src);
        }

        private static UiGlyph Parse(string src)
        {
            var rows = src.Split('|');
            var r = new bool[rows.Length][];
            for (int i = 0; i < rows.Length; i++)
            {
                r[i] = new bool[rows[i].Length];
                for (int q = 0; q < rows[i].Length; q++) r[i][q] = rows[i][q] == '#';
            }
            return new UiGlyph { Rows = r, W = rows[0].Length };
        }

        private static Dictionary<string, FontTable> BuildFonts()
        {
            return new Dictionary<string, FontTable> { { "mini", Mini() }, { "big", Big() } };
        }

        /// <summary>一个字：字形、在整词里的左边缘、字宽与字高。</summary>
        public sealed class UiLetter
        {
            public UiGlyph G;
            public char Ch;
            public float X;
            public int W;
            public int H;
        }

        public sealed class UiWord
        {
            public List<UiLetter> Letters = new List<UiLetter>();
            public float W;
            public int H;
        }

        public sealed class UiGlyph
        {
            public bool[][] Rows;
            public int W;
        }

        /// <summary>逐字排版（上游 spell）：按字体字距排开，空格取 space 宽。</summary>
        public static UiWord Spell(string str, string font = "big")
        {
            if (!Fonts.TryGetValue(font, out var F)) F = Fonts["big"];
            var word = new UiWord { H = F.H };
            float x = 0;
            foreach (char ch in str)
            {
                UiGlyph g = null;
                if (!F.Glyphs.TryGetValue(ch, out g) && !F.Glyphs.TryGetValue(char.ToUpperInvariant(ch), out g)) g = null;
                int w = g != null ? g.W : F.Space;
                word.Letters.Add(new UiLetter { G = g, Ch = ch, X = x, W = w, H = F.H });
                x += w + F.Gap;
            }
            word.W = Math.Max(0f, x - F.Gap);
            return word;
        }

        /// <summary>整词一项（上游 drawWord 的 items 元素）。</summary>
        public struct UiItem
        {
            public UiGlyph G;
            public float X, Y, Sx, Sy;
            public float A;
            public float Flash;
            public float Slant;
        }

        /// <summary>整词着色风格（上游 drawWord 的 st）。</summary>
        public struct UiStyle
        {
            public uint[] Fill;
            public uint Edge;
            public uint Under;
            public uint Outline;
            public uint Shadow;
            public uint Glint;
            public int Ow;
            public float? Shine;
            public float ShineY;
        }

        /// <summary>
        /// 整词手绘：逐字母的上下渐变填充、上亮边/下暗边/左侧受光、1px 描边与投影、
        /// 对角扫光与白闪。slant 为整字斜切（按行步进整像素）。
        /// </summary>
        public static void DrawWord(PxPainter p, IList<UiItem> items, UiStyle st)
        {
            if (items == null || items.Count == 0) return;
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var it in items)
            {
                int gh = it.G.Rows.Length;
                float h = gh * it.Sy, w = it.G.W * it.Sx, sl = Math.Abs(it.Slant) * gh;
                x0 = Math.Min(x0, it.X - sl); x1 = Math.Max(x1, it.X + w + sl);
                y0 = Math.Min(y0, it.Y); y1 = Math.Max(y1, it.Y + h);
            }
            int ow = st.Ow > 0 ? st.Ow : 1;
            x0 = (float)Math.Floor(x0) - 1 - ow; y0 = (float)Math.Floor(y0) - 1 - ow;
            x1 = (float)Math.Ceiling(x1) + 2 + ow; y1 = (float)Math.Ceiling(y1) + 3 + ow;
            int W = (int)(x1 - x0), H = (int)(y1 - y0);
            if (W <= 0 || H <= 0) return;
            var ids = new int[W * H];
            var edges = new byte[W * H];

            for (int k = 0; k < items.Count; k++)
            {
                var it = items[k];
                var g = it.G; int gh = g.Rows.Length;
                float h = gh * it.Sy, bot = it.Y + h, sl = it.Slant;
                for (float py = (float)Math.Floor(it.Y); py < (float)Math.Ceiling(bot); py++)
                {
                    int gy = (int)Math.Floor((py + 0.5f - it.Y) / it.Sy);
                    if (gy < 0 || gy >= gh) continue;
                    float shift = (float)Math.Round(((bot - py - 0.5f) / it.Sy) * sl);
                    float ry = py + 0.5f - it.Y - gy * it.Sy;
                    var row = g.Rows[gy];
                    for (float px = (float)Math.Floor(it.X + shift) - 1; px <= (float)Math.Ceiling(it.X + shift + g.W * it.Sx); px++)
                    {
                        float fx = px + 0.5f - it.X - shift;
                        int gx = (int)Math.Floor(fx / it.Sx);
                        if (gx < 0 || gx >= g.W || !row[gx]) continue;
                        int i = (int)((py - y0) * W + (px - x0));
                        if (i < 0 || i >= W * H) continue;
                        ids[i] = k + 1;
                        bool[] up = gy > 0 ? g.Rows[gy - 1] : null;
                        bool[] dn = gy < gh - 1 ? g.Rows[gy + 1] : null;
                        Func<bool[], bool> open = (r) => r == null || (!r[gx] && (gx == 0 || !r[gx - 1]) && (gx == g.W - 1 || !r[gx + 1]));
                        byte e = 0;
                        if (ry < 1f && open(up)) e |= 1;
                        if (ry >= it.Sy - 1f && open(dn)) e |= 2;
                        float rx = fx - gx * it.Sx;
                        if (rx < 1f && !(gx > 0 && row[gx - 1])) e |= 4;
                        edges[i] = e;
                    }
                }
            }

            Func<float, float, int> at = (x, y) =>
            {
                if (x < x0 || y < y0 || x >= x1 || y >= y1) return 0;
                return ids[(int)((y - y0) * W + (x - x0))];
            };

            var F = st.Fill; int nF = F.Length;
            bool hasShine = st.Shine.HasValue;
            for (float y = y0; y < y1; y++)
            for (float x = x0; x < x1; x++)
            {
                int id = at(x, y);
                if (id != 0)
                {
                    var it = items[id - 1];
                    int gh = it.G.Rows.Length;
                    float v = (y + 0.5f - it.Y) / (gh * it.Sy);
                    int fi = Math.Min(nF - 1, Math.Max(0, (int)Math.Floor((1f - v) * nF)));
                    uint c = F[fi];
                    int e = edges[(int)((y - y0) * W + (x - x0))];
                    if ((e & 1) != 0) c = st.Edge != 0 ? st.Edge : F[nF - 1];
                    else if ((e & 2) != 0) c = st.Under != 0 ? st.Under : F[0];
                    else if ((e & 4) != 0 && fi < nF - 1) c = F[fi + 1];
                    if (hasShine)
                    {
                        float sy0 = st.ShineY != 0 ? st.ShineY : y0;
                        float d = Math.Abs(x + 0.5f - (y + 0.5f - sy0) * 0.6f - st.Shine.Value);
                        if (d < 1.1f) c = PxColor.White;
                        else if (d < 2.4f) c = st.Glint != 0 ? st.Glint : PxColor.White;
                    }
                    if (it.Flash > 0.6f || (it.Flash > 0.25f && v < 0.5f)) c = PxColor.White;
                    p.Dot(x, y, c, it.A != 0 ? it.A : 1f);
                    continue;
                }
                int n = 0;
                for (int dy = -ow; dy <= ow && n == 0; dy++)
                for (int dx = -ow; dx <= ow && n == 0; dx++)
                    if (ow < 2 || Math.Abs(dx) + Math.Abs(dy) < 4) n = at(x + dx, y + dy);
                if (n != 0)
                {
                    p.Dot(x, y, st.Outline, items[n - 1].A != 0 ? items[n - 1].A : 1f);
                    continue;
                }
                if (st.Shadow != 0)
                {
                    // 上游此处是逻辑或（取第一个非零 id），不是按位或：按位或会把相邻字母 id 合成越界下标
                    int s = at(x - ow, y - 1 - ow);
                    if (s == 0) s = at(x + 1 - ow, y - 1 - ow);
                    if (s == 0) s = at(x - ow, y - ow);
                    if (s > 0 && s <= items.Count) p.Dot(x, y, st.Shadow, (items[s - 1].A != 0 ? items[s - 1].A : 1f) * 0.9f);
                }
            }
        }

        /// <summary>把整词按基准缩放排成一组绘制项（sx/sy 可分别再拉伸，slant 斜切，flash 白闪，a 透明度）。</summary>
        public static List<UiItem> WordItems(PxUiLib.UiWord word, float x0, float y0, float sx, float sy,
            float flash = 0f, float a = 1f, float slant = 0f)
        {
            var items = new List<UiItem>();
            if (word == null) return items;
            foreach (var L in word.Letters)
            {
                if (L.G == null) continue;
                items.Add(new UiItem
                {
                    G = L.G,
                    X = x0 + L.X * sx,
                    Y = y0,
                    Sx = sx,
                    Sy = sy,
                    A = a,
                    Flash = flash,
                    Slant = slant
                });
            }
            return items;
        }

        /// <summary>HUD 底板配色（上游 panel 的 col）。</summary>
        public struct UiPanelCol
        {
            public uint Outline, Rim, Top, Body, Low;
        }

        /// <summary>圆角矩形底板：暗描边、上亮沿、向下变暗的体、下沿暗边，可选对角扫光。</summary>
        public static void Panel(PxPainter p, float x, float y, float w, float h, UiPanelCol col,
            float r = 3f, float a = 1f, float? shine = null)
        {
            if (w < 2 || h < 2) return;
            float X1 = x + w, Y1 = y + h;
            p.Shade(x, y, X1, Y1, (px, py, o) =>
            {
                float cx = Math.Max(Math.Max(x + r - px, 0), px - (X1 - r));
                float cy = Math.Max(Math.Max(y + r - py, 0), py - (Y1 - r));
                float e = cx > 0 && cy > 0 ? r - (float)Math.Sqrt(cx * cx + cy * cy)
                    : Math.Min(Math.Min(px - x, X1 - px), Math.Min(py - y, Y1 - py));
                if (e < 0) return;
                o.A = a;
                if (e < 1) { o.C = col.Outline; return; }
                if (py - y < 2) { o.C = col.Rim; return; }
                if (Y1 - py < 2) { o.C = col.Low; return; }
                if (shine.HasValue)
                {
                    float d = Math.Abs(px - (py - y) * 0.6f - shine.Value);
                    if (d < 1.3f) { o.C = PxColor.White; return; }
                    if (d < 3f) { o.C = col.Rim; return; }
                }
                o.C = py - y < h * 0.45f ? col.Top : col.Body;
            });
        }

        /// <summary>整像素衰减抖动（上游 shake）：返回 (dx, dy)。</summary>
        public static (float dx, float dy) Shake(float t, float amp, float t0 = 0f, float len = 0.3f, int seed = 1)
        {
            if (t < t0 || t > t0 + len) return (0f, 0f);
            float k = 1f - (t - t0) / len;
            float hz = 32f;
            float dx = (float)Math.Round(PxMath.Noise(t * hz, seed) * amp * k * 1.7f);
            float dy = (float)Math.Round(PxMath.Noise(t * hz, seed + 7) * amp * k * 1.3f);
            return (dx, dy);
        }

        /// <summary>13×12 HUD 心形点阵（上游 HEART）。</summary>
        public static readonly string[] Heart =
        {
            "..kkk...kkk..",
            ".khhok.khook.",
            "khwhookoooomk",
            "khwoooooooomk",
            "khoooooooommk",
            "kooooooooomdk",
            ".kooooooomdk.",
            "..kooooomdk..",
            "...kooomdk...",
            "....komdk....",
            ".....kdk.....",
            "......k......"
        };

        /// <summary>心形配色映射：C[0] 描边、C[5] 亮面、C[4] 体、C[3] 侧面、C[2] 暗部，w 白高光。</summary>
        public static Func<char, uint> HeartPal(uint[] C)
        {
            return ch =>
            {
                switch (ch)
                {
                    case 'k': return C[0];
                    case 'w': return PxColor.White;
                    case 'h': return C[5];
                    case 'o': return C[4];
                    case 'm': return C[3];
                    case 'd': return C[2];
                    default: return 0u;
                }
            };
        }

        /// <summary>五角星顶点表（上游 shapes.star）：外圈 r1、内凹 r0，n 角。</summary>
        public static List<float[]> Star(float cx, float cy, float r0, float r1, int n = 5, float rot = -(float)Math.PI / 2)
        {
            var pts = new List<float[]>();
            for (int i = 0; i < n * 2; i++)
            {
                float a = rot + (i * (float)Math.PI) / n;
                float r = i % 2 != 0 ? r0 : r1;
                pts.Add(new[] { cx + (float)Math.Cos(a) * r, cy + (float)Math.Sin(a) * r });
            }
            return pts;
        }
    }
}
