using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomainField 的分册：盘内阵纹主题（<see cref="PxMotifStyle"/>）= 环带 12 位阵纹 + 内场装饰。
    // 全部画在 96×72 逻辑格上（整格硬边）；默认 Glyphs = 引火·留温原版（图腾 + 辐条 + 菱形钉，逐像素不动）。
    public abstract partial class PxTechDomainField
    {
        private void PaintMotif(float k, bool hot)
        {
            switch (Motif)
            {
                case PxMotifStyle.Meander: PaintMotifMeander(k, hot); break;
                case PxMotifStyle.Slash: PaintMotifSlash(k, hot); break;
                case PxMotifStyle.Bone: PaintMotifBone(k, hot); break;
                case PxMotifStyle.Wave: PaintMotifWave(k, hot); break;
                case PxMotifStyle.Lotus: PaintMotifLotus(k, hot); break;
                case PxMotifStyle.Star: PaintMotifStar(k, hot); break;
                case PxMotifStyle.Ash: PaintMotifAsh(k, hot); break;
                case PxMotifStyle.Gold: PaintMotifGold(k, hot); break;
                case PxMotifStyle.Wheel: PaintMotifWheel(k, hot); break;
                case PxMotifStyle.Scales: PaintMotifScales(k, hot); break;
                case PxMotifStyle.Feathers: PaintMotifFeathers(k, hot); break;
                case PxMotifStyle.Web: PaintMotifWeb(k, hot); break;
                case PxMotifStyle.Strata: PaintMotifStrata(k, hot); break;
                case PxMotifStyle.Pour: PaintMotifPour(k, hot); break;
                case PxMotifStyle.Throne: PaintMotifThrone(k, hot); break;
                case PxMotifStyle.Rain: PaintMotifRain(k, hot); break;
                case PxMotifStyle.Voids: PaintMotifVoids(k, hot); break;
                case PxMotifStyle.Crater: PaintMotifCrater(k, hot); break;
                case PxMotifStyle.Rings: PaintMotifRings(k, hot); break;
                case PxMotifStyle.Bell: PaintMotifBell(k, hot); break;
                case PxMotifStyle.Vortex: PaintMotifVortex(k, hot); break;
                default:
                    PaintGlyphs(k, hot);
                    PaintSpokes(k, hot);
                    PaintStuds(k, hot);
                    break;
            }
        }

        // ================= 小图标工具：居中贴一张字符画（数字 = 色板下标） =================

        private void PutArt(int cx, int cy, string[] rows, bool hot)
        {
            int h = rows.Length;
            for (int j = 0; j < h; j++)
            {
                string r = rows[j];
                int w = r.Length;
                int x0 = cx - w / 2, y0 = cy - h / 2;
                for (int i = 0; i < w; i++)
                {
                    char c = r[i];
                    if (c == '.' || c == ' ') continue;
                    int ci = c <= '9' ? c - '0' : c - 'A' + 10;
                    Put(x0 + i, y0 + j, Hot(ci, hot));
                }
            }
        }

        // ================= Glyphs：留温原版（12 图腾 + 8 辐条 + 8 菱形钉） =================

        private static readonly string[][] GlyphRows =
        {
            new[] { ".B.", "BWB", ".B." },   // 0 菱形钉 ◆
            new[] { "BB", "BB" },            // 1 方块阵 ■
            new[] { ".B.", "BWB", ".B." },   // 2 十字星 ✚
            new[] { "B.B", ".W.", "B.B" },   // 3 符点阵
        };
        private static readonly int[] GlyphB = { CiYellow, CiYellow, CiAmber, CiOrange };
        private static readonly int[] GlyphW = { CiWhite, CiYellow, CiLyel, CiYellow };

        private void PaintGlyphs(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                int gx = (int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k);
                int gy = (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k);
                int kind = i % 4;
                string[] rows = GlyphRows[kind];
                int hh = rows.Length;
                for (int j = 0; j < hh; j++)
                {
                    string r = rows[j];
                    for (int ii = 0; ii < r.Length; ii++)
                    {
                        char ch = r[ii];
                        if (ch == '.') continue;
                        int ci = ch == 'B' ? GlyphB[kind] : GlyphW[kind];
                        if (hot) ci = PulseUp(ci);
                        Put(gx + ii - 1, gy + j - (hh >> 1), ci);
                    }
                }
            }
        }

        private void PaintSpokes(float k, bool hot)
        {
            const int NS = 8;
            int c0 = hot ? PulseUp(CiYellow) : CiYellow;
            int c1 = hot ? PulseUp(CiOrange) : CiOrange;
            for (int i = 0; i < NS; i++)
            {
                float th = (i + 0.5f) / NS * Tau + 0.12f;
                const float r0 = 0.600f, r1 = 0.775f;
                int steps = (int)Math.Round((r1 - r0) * 26f * k) + 6;
                for (int t = 0; t <= steps; t++)
                {
                    float ph = (float)t / steps;
                    float rho = r0 + (r1 - r0) * ph;
                    Put((int)Math.Round(GridCx + Math.Cos(th) * RX * rho * k),
                        (int)Math.Round(GridCy + Math.Sin(th) * RY * rho * k), c0);
                    Put((int)Math.Round(GridCx + Math.Cos(th + 0.045f) * RX * rho * k),
                        (int)Math.Round(GridCy + Math.Sin(th + 0.045f) * RY * rho * k), c1);
                }
            }
        }

        private void PaintStuds(float k, bool hot)
        {
            const int NS = 8;
            for (int i = 0; i < NS; i++)
            {
                float th = (i + 0.5f) / NS * Tau + 0.12f;
                int px = (int)Math.Round(GridCx + Math.Cos(th) * RX * 0.485f * k);
                int py = (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.485f * k);
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        int m = Math.Abs(dx) + Math.Abs(dy);
                        int ci;
                        if (m <= 1) ci = m == 0 ? CiPale : CiYellow;
                        else if (m == 2) ci = CiOrange;
                        else if (Math.Abs(dx) == 2 && Math.Abs(dy) == 2) ci = CiOrangeRed;
                        else continue;
                        if (hot) ci = PulseUp(ci);
                        Put(px + dx, py + dy, ci);
                    }
            }
        }

        // ================= 1. Meander：续薪回纹（方形回纹 8 位 + 向心续火箭矢） =================

        private static readonly string[] IconMeander =
        {
            "AAAAA",
            "....A",
            "AAAAA",
            "A....",
            "AAAAA",
        };

        private void PaintMotifMeander(float k, bool hot)
        {
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.862f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.862f * k), IconMeander, hot);
            }
            // 8 支向心续火箭：从环带内侧射向盘心，箭尖亮
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                for (int j = 0; j <= 11; j++)
                {
                    float rho = 0.66f - 0.030f * j;
                    int ci = j >= 9 ? CiLyel : (j >= 5 ? CiYellow : CiAmber);
                    PutF(GridCx + cs * RX * rho * k, GridCy + sn * RY * rho * k, Hot(ci, hot));
                    if (j >= 8)
                    {
                        PutF(GridCx + cs * RX * rho * k - sn * 0.9f, GridCy + sn * RY * rho * k + cs * 0.9f, Hot(CiYellow, hot));
                        PutF(GridCx + cs * RX * rho * k + sn * 0.9f, GridCy + sn * RY * rho * k - cs * 0.9f, Hot(CiYellow, hot));
                    }
                }
            }
        }

        // ================= 2. Slash：焦风斜切（12 道斜切符 + 6 对斜风短划） =================

        private static readonly string[] IconSlash =
        {
            "...A",
            "..AB",
            ".AB.",
            "AB..",
        };

        private void PaintMotifSlash(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconSlash, hot);
            }
            for (int s = 0; s < 6; s++)
            {
                float th = (float)s / 6f * Tau + 0.30f;
                float px = GridCx + (float)Math.Cos(th) * RX * 0.52f * k;
                float py = GridCy + (float)Math.Sin(th) * RY * 0.52f * k;
                for (int j = 0; j < 5; j++)
                    PutF(px + j - 2, py - j + 2, Hot(j == 4 ? CiLyel : (j >= 2 ? CiYellow : CiAmber), hot));
                for (int j = 0; j < 4; j++)
                    PutF(px + j - 2, py - j + 4, Hot(CiOrangeRed, hot));
            }
        }

        // ================= 3. Bone：熔脉骨阵（12 骨节 + 12 道弯肋 + 熔脉点） =================

        private static readonly string[] IconBone =
        {
            "CC",
            "AA",
            "AA",
            "AA",
            "CC",
        };

        private void PaintMotifBone(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconBone, hot);
            }
            for (int s = 0; s < 6; s++)
            {
                float th = (float)s / 6f * Tau + 0.26f;
                for (int j = 0; j <= 10; j++)
                {
                    float rho = 0.34f + 0.036f * j;
                    for (int e = -1; e <= 1; e += 2)
                    {
                        float ang = th + e * 0.24f * (j / 10f);
                        int ci = j >= 8 ? CiPale : (j >= 4 ? CiAmber : CiOrangeRed);
                        PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                            GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                    }
                }
            }
        }

        // ================= 4. Wave：连波火环（锯齿波纹环带 + 三圈波浪环） =================

        private void PaintMotifWave(float k, bool hot)
        {
            for (int n = 0; n < 720; n++)
            {
                float ang = (float)n / 720f * Tau;
                float rho = 0.862f + 0.022f * (float)Math.Sin(12f * ang);
                PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                    GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(CiAmber, hot));
                PutF(GridCx + (float)Math.Cos(ang) * RX * (rho + 0.014f) * k,
                    GridCy + (float)Math.Sin(ang) * RY * (rho + 0.014f) * k, Hot(CiYellow, hot));
            }
            for (int b = 0; b < 3; b++)
            {
                float baseRho = 0.46f + 0.12f * b;
                int ci = b == 0 ? CiYellow : (b == 1 ? CiOrange : CiAmber);
                for (int n = 0; n < 360; n++)
                {
                    float ang = (float)n / 360f * Tau;
                    float rho = baseRho + 0.020f * (float)Math.Sin(8f * ang + b * 1.3f);
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                }
            }
        }

        // ================= 5. Lotus：心炉莲阵（12 莲瓣符 + 8 大莲瓣 + 心环） =================

        private static readonly string[] IconLotus =
        {
            ".9.",
            "9B9",
            "9B9",
            ".9.",
        };

        private void PaintMotifLotus(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconLotus, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.3927f;
                for (int j = 0; j <= 13; j++)
                {
                    float rho = 0.18f + 0.026f * j;
                    int ci = j >= 11 ? CiPale : (j >= 6 ? CiLyel : (j >= 3 ? CiAmber : CiOrangeRed));
                    PutF(GridCx + (float)Math.Cos(th) * RX * rho * k,
                        GridCy + (float)Math.Sin(th) * RY * rho * k, Hot(ci, hot));
                    if (j >= 3 && j <= 10)
                    {
                        PutF(GridCx + (float)Math.Cos(th + 0.10f) * RX * rho * k,
                            GridCy + (float)Math.Sin(th + 0.10f) * RY * rho * k, Hot(CiOrangeRed, hot));
                        PutF(GridCx + (float)Math.Cos(th - 0.10f) * RX * rho * k,
                            GridCy + (float)Math.Sin(th - 0.10f) * RY * rho * k, Hot(CiOrangeRed, hot));
                    }
                }
            }
            RingInto(0.17f, CiLyel, k, hot);
        }

        // ================= 6. Star：裂天星阵（12 星芒符 + 8 道星裂射线） =================

        private static readonly string[] IconStar =
        {
            "..A..",
            "..A..",
            "AACAA",
            "..A..",
            "..A..",
        };

        private void PaintMotifStar(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconStar, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.3927f;
                for (int j = 0; j <= 24; j++)
                {
                    float rho = 0.16f + 0.0258f * j;
                    int ci = j >= 22 ? CiPale : (j >= 14 ? CiYellow : (j >= 6 ? CiAmber : CiOrangeRed));
                    float fx = GridCx + (float)Math.Cos(th) * RX * rho * k;
                    float fy = GridCy + (float)Math.Sin(th) * RY * rho * k;
                    PutF(fx, fy, Hot(ci, hot));
                    if (j >= 20)
                    {
                        PutF(fx - (float)Math.Sin(th) * 0.9f, fy + (float)Math.Cos(th) * 0.9f, Hot(CiLyel, hot));
                        PutF(fx + (float)Math.Sin(th) * 0.9f, fy - (float)Math.Cos(th) * 0.9f, Hot(CiLyel, hot));
                    }
                }
            }
        }

        // ================= 7. Ash：灰烬伏火阵（12 灰丘 + 8 伏火堆） =================

        private static readonly string[] IconAsh =
        {
            ".66.",
            "3443",
        };

        private void PaintMotifAsh(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconAsh, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                int px = (int)Math.Round(GridCx + Math.Cos(th) * RX * 0.48f * k);
                int py = (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.48f * k);
                Put(px - 1, py, Hot(CiSoilL, hot));
                Put(px, py, Hot(CiVerm, hot));
                Put(px + 1, py, Hot(CiSoilL, hot));
                Put(px, py - 1, Hot(CiDim, hot));
            }
        }

        // ================= 8. Gold：归位金轮（12 金珠 + 8 根金辐 + 轮毂环） =================

        private static readonly string[] IconGem =
        {
            ".B.",
            "BCB",
            ".B.",
        };

        private void PaintMotifGold(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconGem, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (i + 0.5f) / 8f * Tau + 0.12f;
                for (int j = 0; j <= 17; j++)
                {
                    float rho = 0.30f + 0.026f * j;
                    int ci = j >= 15 ? CiPale : (j >= 9 ? CiLyel : (j >= 4 ? CiYellow : CiAmber));
                    PutF(GridCx + (float)Math.Cos(th) * RX * rho * k,
                        GridCy + (float)Math.Sin(th) * RY * rho * k, Hot(ci, hot));
                    PutF(GridCx + (float)Math.Cos(th + 0.045f) * RX * rho * k,
                        GridCy + (float)Math.Sin(th + 0.045f) * RY * rho * k, Hot(CiAmber, hot));
                }
            }
            RingInto(0.30f, CiYellow, k, hot);
            RingInto(0.74f, CiAmber, k, hot);
            for (int i = 0; i < 8; i++)
            {
                float th = (i + 0.5f) / 8f * Tau + 0.12f;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.52f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.52f * k), IconGem, hot);
            }
        }

        // ================= 9. Wheel：轮焰环内转（12 轮齿符 + 轮毂双环） =================

        private static readonly string[] IconWheel =
        {
            "BC",
            "A9",
            "87",
        };

        private void PaintMotifWheel(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconWheel, hot);
            }
            RingInto(0.34f, CiOrangeRed, k, hot);
            RingInto(0.26f, CiAmber, k, hot);
        }

        // ================= 10. Scales：龙鳞阵（12 鳞符 + 三道扇贝鳞环） =================

        private static readonly string[] IconScale =
        {
            ".BB.",
            "B..B",
            ".BB.",
        };

        private void PaintMotifScales(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconScale, hot);
            }
            for (int b = 0; b < 3; b++)
            {
                float baseRho = 0.44f + 0.12f * b;
                int ci = b == 0 ? CiYellow : (b == 1 ? CiAmber : CiOrangeRed);
                for (int n = 0; n < 360; n++)
                {
                    float ang = (float)n / 360f * Tau;
                    float rho = baseRho + 0.030f * Math.Abs((float)Math.Sin(6f * ang));
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                }
            }
        }

        // ================= 11. Feathers：凤羽阵（10 羽符 + 8 支大羽） =================

        private static readonly string[] IconFeather =
        {
            ".B.",
            "B9.",
            ".B9",
            "..9",
        };

        private void PaintMotifFeathers(float k, bool hot)
        {
            const int NG = 10;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconFeather, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                for (int j = 0; j <= 14; j++)
                {
                    float rho = 0.18f + 0.036f * j;
                    int ci = j >= 12 ? CiPale : (j >= 7 ? CiLyel : (j >= 3 ? CiAmber : CiOrangeRed));
                    PutF(GridCx + (float)Math.Cos(th) * RX * rho * k,
                        GridCy + (float)Math.Sin(th) * RY * rho * k, Hot(ci, hot));
                    if (j >= 2 && j <= 11 && (j & 1) == 0)
                    {
                        PutF(GridCx + (float)Math.Cos(th + 0.16f) * RX * rho * k,
                            GridCy + (float)Math.Sin(th + 0.16f) * RY * rho * k, Hot(CiOrangeRed, hot));
                        PutF(GridCx + (float)Math.Cos(th - 0.16f) * RX * rho * k,
                            GridCy + (float)Math.Sin(th - 0.16f) * RY * rho * k, Hot(CiAmber, hot));
                    }
                }
            }
        }

        // ================= 12. Web：劫灰裂网（12 破口符 + 8 道锯齿裂纹 + 2 圈网环） =================

        private static readonly string[] IconWeb =
        {
            ".8.",
            "8C8",
            ".8.",
        };

        private void PaintMotifWeb(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconWeb, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                for (int j = 0; j <= 28; j++)
                {
                    float rho = 0.12f + 0.026f * j;
                    float jit = (H1(i * 7.1f + j * 0.5f) - 0.5f) * 0.045f;
                    float ang = th + jit;
                    int ci = j >= 24 ? CiLyel : (j >= 14 ? CiAmber : CiOrangeRed);
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                }
            }
            float[] bases = { 0.42f, 0.68f };
            for (int b = 0; b < 2; b++)
            {
                for (int n = 0; n < 360; n++)
                {
                    float ang = (float)n / 360f * Tau;
                    float rho = bases[b] + 0.022f * (float)Math.Sin(9f * ang + bases[b] * 10f);
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(b == 0 ? CiAmber : CiOrangeRed, hot));
                }
            }
        }

        // ================= 13. Strata：劫灰叠场（12 叠层短弧 + 两圈层环 + 灰丘） =================

        private void PaintMotifStrata(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th0 = (float)i / NG * Tau;
                for (int d = -2; d <= 2; d++)
                {
                    float ang = th0 + d * 0.045f;
                    PutF(GridCx + (float)Math.Cos(ang) * RX * 0.852f * k,
                        GridCy + (float)Math.Sin(ang) * RY * 0.852f * k, Hot(CiOrangeRed, hot));
                    PutF(GridCx + (float)Math.Cos(ang) * RX * 0.882f * k,
                        GridCy + (float)Math.Sin(ang) * RY * 0.882f * k, Hot(CiAmber, hot));
                }
            }
            RingInto(0.56f, CiOrangeRed, k, hot);
            RingInto(0.40f, CiAmber, k, hot);
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.685f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.685f * k), IconAsh, hot);
            }
        }

        // ================= 14. Pour：炉倾泻釜（10 滴火符 + 一条斜向泻流带） =================

        private static readonly string[] IconDrop =
        {
            "BB",
            "99",
        };

        private void PaintMotifPour(float k, bool hot)
        {
            const int NG = 10;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconDrop, hot);
            }
            // 泻流带：自左上盘沿斜穿到右下盘沿的 5 格宽熔流（中亮边暗）
            float x0 = -0.82f * RX * k, y0 = -0.64f * RY * k;
            float x1 = 0.82f * RX * k, y1 = 0.64f * RY * k;
            float dx = x1 - x0, dy = y1 - y0;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1f) return;
            float ux = dx / len, uy = dy / len, pxn = -uy, pyn = ux;
            int steps = (int)len;
            for (int s = 0; s <= steps; s++)
            {
                float fx = x0 + ux * s, fy = y0 + uy * s;
                float u = fx / (RX * k), v = fy / (RY * k);
                if (u * u + v * v > 0.93f * 0.93f) continue;
                for (int w = -2; w <= 2; w++)
                {
                    int ci = w == 0 ? CiPale : (Math.Abs(w) == 1 ? CiLyel : CiOrangeRed);
                    PutF(GridCx + fx + pxn * w, GridCy + fy + pyn * w, Hot(ci, hot));
                }
            }
        }

        // ================= 15. Throne：炎皇皇纹（12 小冠符 + 三道云浪环 + 8 道俯火） =================

        private static readonly string[] IconCrown =
        {
            "A.A",
            "AAA",
            "9.9",
        };

        private void PaintMotifThrone(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconCrown, hot);
            }
            for (int b = 0; b < 3; b++)
            {
                float baseRho = 0.44f + 0.14f * b;
                int ci = b == 0 ? CiAmber : (b == 1 ? CiLyel : CiYellow);
                for (int n = 0; n < 360; n++)
                {
                    float ang = (float)n / 360f * Tau;
                    float rho = baseRho + 0.024f * (0.5f + 0.5f * (float)Math.Cos(8f * ang));
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                }
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f;
                PutF(GridCx + (float)Math.Cos(th) * RX * 0.830f * k, GridCy + (float)Math.Sin(th) * RY * 0.830f * k, Hot(CiOrangeRed, hot));
                PutF(GridCx + (float)Math.Cos(th - 0.02f) * RX * 0.800f * k, GridCy + (float)Math.Sin(th - 0.02f) * RY * 0.800f * k, Hot(CiLyel, hot));
                PutF(GridCx + (float)Math.Cos(th - 0.04f) * RX * 0.770f * k, GridCy + (float)Math.Sin(th - 0.04f) * RY * 0.770f * k, Hot(CiPale, hot));
            }
        }

        // ================= 16. Rain：万炎归雨（12 星符 + 内场星点阵） =================

        private void PaintMotifRain(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconGem, hot);
            }
            for (int gy = 0; gy < GridH; gy++)
            {
                float v = (gy - GridCy) / (RY * k);
                int row = gy * GridW;
                for (int gx = 0; gx < GridW; gx++)
                {
                    float u = (gx - GridCx) / (RX * k);
                    float rho = (float)Math.Sqrt(u * u + v * v);
                    if (rho < 0.13f || rho > 0.82f) continue;
                    if (rho > 0.835f) continue;
                    float h = H2(gx * 3 + 1, gy * 5 + 2);
                    if (h < 0.030f) _grid[row + gx] = Hot(CiPale, hot);
                    else if (h < 0.048f) _grid[row + gx] = Hot(CiAmber, hot);
                    else if (h < 0.062f) _grid[row + gx] = Hot(CiLyel, hot);
                }
            }
        }

        // ================= 17. Voids：终炎尽路（12 白蚀珠 + 三道白蚀环） =================

        private void PaintMotifVoids(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconGem, hot);
            }
            RingInto(0.740f, CiLyel, k, hot);
            RingInto(0.545f, CiAmber, k, hot);
            RingInto(0.355f, CiOrangeRed, k, hot);
        }

        // ================= 18. Crater：焦土火口阵（10 火口符 + 8 内场火口 + 8 道短裂纹） =================

        private static readonly string[] IconCrater =
        {
            ".88.",
            "8CC8",
            ".88.",
        };

        private void PaintMotifCrater(float k, bool hot)
        {
            const int NG = 10;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconCrater, hot);
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.3927f;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.50f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.50f * k), IconWeb, hot);
                for (int j = 0; j <= 7; j++)
                {
                    float rho = 0.24f + 0.045f * j;
                    float jit = (H1(i * 5.3f + j * 0.7f) - 0.5f) * 0.05f;
                    PutF(GridCx + (float)Math.Cos(th + jit) * RX * rho * k,
                        GridCy + (float)Math.Sin(th + jit) * RY * rho * k, Hot(j >= 5 ? CiOrangeRed : CiOrange, hot));
                }
            }
        }

        // ================= 19. Rings：同心环（环火 / 火尽：两圈净环） =================

        private void PaintMotifRings(float k, bool hot)
        {
            RingInto(0.770f, CiAmber, k, hot);
            RingInto(0.545f, CiOrangeRed, k, hot);
        }

        // ================= 20. Bell：炉鸣声纹（12 声纹符 + 四圈同心声波环） =================

        private static readonly string[] IconBell =
        {
            "B",
            "C",
            "B",
        };

        private void PaintMotifBell(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconBell, hot);
            }
            RingInto(0.30f, CiLyel, k, hot);
            RingInto(0.46f, CiAmber, k, hot);
            RingInto(0.60f, CiOrangeRed, k, hot);
            RingInto(0.72f, CiOrange, k, hot);
        }

        // ================= 21. Vortex：天炽热涡（12 涡符 + 三道螺旋臂） =================

        private static readonly string[] IconVortex =
        {
            "BC",
            "A9",
        };

        private void PaintMotifVortex(float k, bool hot)
        {
            const int NG = 12;
            for (int i = 0; i < NG; i++)
            {
                float th = (i + 0.5f) / NG * Tau - Pi;
                PutArt((int)Math.Round(GridCx + Math.Cos(th) * RX * 0.868f * k),
                    (int)Math.Round(GridCy + Math.Sin(th) * RY * 0.868f * k), IconVortex, hot);
            }
            for (int arm = 0; arm < 3; arm++)
            {
                for (int n = 0; n <= 58; n++)
                {
                    float rho = 0.14f + 0.66f * n / 58f;
                    float ang = arm * Tau / 3f + 3.0f * rho + 0.5f;
                    int ci = n >= 50 ? CiPale : (n >= 32 ? CiLyel : (n >= 14 ? CiAmber : CiOrangeRed));
                    PutF(GridCx + (float)Math.Cos(ang) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang) * RY * rho * k, Hot(ci, hot));
                    PutF(GridCx + (float)Math.Cos(ang + 0.055f) * RX * rho * k,
                        GridCy + (float)Math.Sin(ang + 0.055f) * RY * rho * k, Hot(CiOrangeRed, hot));
                }
            }
        }
    }
}