using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符文法阵（上游 src/fx/arcane/rune-circle.js 的移植）：透视贴地圆阵旋转，追逐光沿外环点亮，
    /// 转动内方、刻度、阵带符文，光粒螺旋升起。
    /// 136×100、原点 (68,80)、时长 4s 循环。
    /// 地面辉光与升腾光粒改编自 Sprite Fusion 开源 mana heal（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRuneCircle : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 100;
        public const int FrameOx = 68;
        public const int FrameOy = 80;
        public const float Duration = 4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("rune-circle", "符文法阵",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float R = 46f;
        private const float RR = 39f;
        private const float RI = 23f;
        private const float RC = 7f;
        private const float SY = 0.3f;
        private const int NR = 12;
        private const int Seed = 8;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxRuneCircle() : this(null, Seed) { }

        public PxRuneCircle(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
        }

        private static (float X, float Y) At(float g, float r)
        {
            return ((float)Math.Cos(g) * r, (float)Math.Sin(g) * r * SY);
        }

        private static float Gap(float a, float b)
        {
            return Math.Abs((float)Math.Atan2(Math.Sin(a - b), Math.Cos(a - b)));
        }

        private void Circle(PxPainter p, bool far)
        {
            uint[] C = _c;
            float ph = _t / D;
            float spin = ph * PxMath.TAU / 4f;
            float chase = ph * PxMath.TAU * 2f;
            bool Lit(float g, float w) => Gap(g, chase) < w || Gap(g, chase + (float)Math.PI) < w;
            uint Tone(float g, uint hi, uint lo) => (float)Math.Sin(g) < 0f ? lo : hi;

            PxArcaneLib.FloorRing(p, 0f, 0f, R, SY,
                g => Lit(g, 0.22f) ? PxColor.White : Lit(g, 0.5f) ? C[6] : Tone(g, C[6], C[5]),
                _ => 1f, g => (float)Math.Sin(g) < 0f == far);
            PxArcaneLib.FloorRing(p, 0f, 0f, RI, SY, g => Tone(g, C[5], C[4]), _ => 1f,
                g => (float)Math.Sin(g) < 0f == far);
            PxArcaneLib.FloorRing(p, 0f, 0f, RC, SY, g => Tone(g, C[6], C[5]), _ => 1f,
                g => (float)Math.Sin(g) < 0f == far);

            // 外环刻度
            for (int j = 0; j < 16; j++)
            {
                float g = spin + ((j + 0.5f) * PxMath.TAU) / 16f;
                if ((float)Math.Sin(g) < 0f != far) continue;
                var (x, y) = At(g, R + 3.5f);
                bool hot = Lit(g, 0.3f);
                p.Px(x, y, hot ? PxColor.White : Tone(g, j % 2 != 0 ? C[5] : C[6], C[4]));
                if (j % 2 == 0)
                {
                    p.Px(x + 1f, y, hot ? C[6] : Tone(g, C[4], C[3]));
                    p.Px(x - 1f, y, hot ? C[6] : Tone(g, C[4], C[3]));
                }
            }

            // 内环反向转动的方
            var pts = new List<(float X, float Y)>();
            for (int k = 0; k < 4; k++)
                pts.Add(At(-spin + k * PxMath.TAU / 4f + (float)Math.PI / 4f, RI));
            for (int k = 0; k < 4; k++)
            {
                var ax = pts[k].X; var ay = pts[k].Y;
                var bx = pts[(k + 1) % 4].X; var by = pts[(k + 1) % 4].Y;
                if ((ay < 0f) != (by < 0f))
                {
                    float u = ay / (ay - by);
                    float mx = ax + (bx - ax) * u;
                    if ((ay < 0f) == far) { bx = mx; by = 0f; } else { ax = mx; ay = 0f; }
                }
                else if ((ay < 0f) != far) continue;
                p.Line(ax, ay, bx, by, far ? C[4] : C[5]);
            }

            // 阵带符文
            var gs = new List<(int K, float G)>();
            for (int k = 0; k < NR; k++)
                gs.Add((k, spin + ((k + 0.5f) * PxMath.TAU) / NR));
            gs.RemoveAll(e => (float)Math.Sin(e.G) < 0f != far);
            gs.Sort((a, b) => Math.Sin(a.G).CompareTo(Math.Sin(b.G)));
            foreach (var e in gs)
            {
                var (x, y) = At(e.G, RR);
                bool hot = Lit(e.G, 0.2f);
                float bob = (float)Math.Sin(ph * PxMath.TAU * 4f + 4f * e.G) * 0.5f;
                int[] glyphSet = { 0, 3, 5 };
                PxArcaneLib.Glyph(p, glyphSet[e.K % 3], x, y - 1f + bob,
                    hot ? PxColor.White : far ? C[5] : C[6], 1f, hot ? C[5] : far ? C[2] : C[3]);
                p.Glow(x, y - 3f, hot ? 10f : 6f, C[5], hot ? 0.5f : far ? 0.12f : 0.22f);
                p.Glow(x, y, 5f, C[4], 0.15f);
            }
        }

        private void Motes(PxPainter p, bool far)
        {
            uint[] C = _c;
            int S = Seed;
            PxArcaneLib.Cycle(_t, D, 76, S * 5 + 1, g => g.Range(1.1f, 1.9f), (age, life, r, i) =>
            {
                float g0 = r.Range(0f, PxMath.TAU);
                float[] r0Set = { R, R, RR, RR, RI };
                float r0 = r.Pick(r0Set);
                float q = age / life;
                float g = g0 + q * r.Range(0.6f, 1.4f);
                if ((float)Math.Sin(g) < 0f != far) return;
                float rr = r0 * (1f - 0.35f * q);
                float h = 2f + PxMath.OutQuad(q) * r.Range(26f, 52f);
                float x = (float)Math.Cos(g) * rr;
                float y = (float)Math.Sin(g) * rr * SY - h;
                float a = Math.Min(1f, q * 5f) * (1f - PxMath.Smooth(0.65f, 1f, q));
                bool big = r.Chance(0.2f);
                uint col = r.Chance(0.3f) ? PxColor.White : r.Chance(0.6f) ? C[6] : C[5];
                PxArcaneLib.Mote(p, x, y, -(float)Math.Sin(g) * rr * 0.8f, -36f * (1f - q) - 10f,
                    col, big ? 1.1f : r.Range(0.55f, 0.9f), a, big ? 0.5f : 0.3f);
            });
            PxArcaneLib.Cycle(_t, D, 14, S * 5 + 2, 0.45f, (age, life, r, i) =>
            {
                float g = r.Range(0f, PxMath.TAU);
                if ((float)Math.Sin(g) < 0f != far) return;
                float rr = r.Range(8f, R);
                float x = (float)Math.Cos(g) * rr;
                float y = (float)Math.Sin(g) * rr * SY - r.Range(6f, 34f);
                float k = (float)Math.Sin(age / life * (float)Math.PI);
                PxSim.Sparkle(p, x, y, 1f + 2.4f * k, C[6], C[5], 0.35f * k);
            });
        }

        public void Update(float dt) { _t += dt; if (_t > D) _t -= D; }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            float pulse = 0.85f + 0.15f * (float)Math.Sin((_t / D) * PxMath.TAU * 4f);
            p.Glow(0f, 0f, R * 1.4f, C[4], 0.24f * pulse);
            for (int s = -1; s <= 1; s += 2)
                p.Glow(s * R * 0.55f, 1f, R * 0.7f, C[5], 0.12f * pulse);
            for (float h = 0f; h < 66f; h += 6f)
                p.Glow(0f, -h, 26f, C[4], 0.11f * pulse * (1f - h / 80f));
            Circle(p, true);
            Motes(p, true);
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            float chase = (_t / D) * PxMath.TAU * 2f;
            Circle(p, false);
            Motes(p, false);
            foreach (float g in new[] { chase, chase + (float)Math.PI })
            {
                var (x, y) = At(g, R);
                PxSim.Sparkle(p, x, y, 2.5f + (float)Math.Sin(_t * 30f) * 0.8f, C[6], C[5], 0.5f);
                p.Glow(x, y, 14f, C[5], 0.4f);
            }
        }
    }
}
