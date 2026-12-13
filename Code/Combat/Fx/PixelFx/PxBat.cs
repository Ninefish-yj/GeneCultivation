using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蝙蝠（上游 critters/bat）：四帧翅膀沿八字轨迹扇动，每拍下击时身体抬起，翼骨沾着月光，
    /// 红眼发光并偶尔闪出星芒，飞行轨迹拖着一道红色余光。
    /// 112×80、原点 (56,40)、时长 2.4s 循环、天空背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBat : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("bat", "蝙蝠", 112, 80, 56, 40, 2.4f, 30, "sky");

        private const float D = 2.4f;
        private const int Flaps = 6;

        private sealed class WingFrame
        {
            public float Arm, Al, Lift;
            public float[] F, Fl;
        }

        private static readonly WingFrame[] Frames =
        {
            new WingFrame { Arm = -58f, Al = 8f, F = new[] { -112f, -76f, -38f }, Fl = new[] { 9f, 11f, 9f }, Lift = 1f },
            new WingFrame { Arm = -18f, Al = 9f, F = new[] { -40f, -12f, 16f }, Fl = new[] { 10f, 11f, 9f }, Lift = 0f },
            new WingFrame { Arm = 28f, Al = 8f, F = new[] { 50f, 72f, 94f }, Fl = new[] { 9f, 10f, 8f }, Lift = -2f },
            new WingFrame { Arm = -42f, Al = 6f, F = new[] { -66f, -38f, -10f }, Fl = new[] { 7f, 8f, 6f }, Lift = -1f },
        };

        private readonly uint[] _c;
        private readonly uint[] _e;
        private readonly int _seed;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-24f, -22f, 48, 40);
        private float _t;

        public PxBat(uint[] palette = null, uint[] eyes = null, int seed = 1)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0c0912"), PxColor.Hex("#1f1629"), PxColor.Hex("#382645"), PxColor.Hex("#5b3f66"),
                PxColor.Hex("#866089"), PxColor.Hex("#b88fb0"), PxColor.Hex("#e8cfe0")
            }, 7);
            _e = PxColor.Fit(eyes ?? new[]
            {
                PxColor.Hex("#8a1020"), PxColor.Hex("#ff3b30"), PxColor.Hex("#ffb04a"), PxColor.Hex("#fff0c0")
            }, 4);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private static (float X, float Y, float Vx) At(float t)
        {
            float a = (t / D) * PxMath.TAU;
            return (22f * (float)Math.Sin(a), 7f * (float)Math.Sin(2f * a), (float)Math.Cos(a));
        }

        private static int FrameAt(float t)
        {
            return (int)Math.Floor(PxMath.Wrap((t / D) * Flaps, 1f) * 4) % 4;
        }

        private sealed class Wing
        {
            public float[] Sh, Wr;
            public List<float[]> Tips, Poly;
        }

        private static Wing WingPts(WingFrame F, float s)
        {
            var sh = new[] { s * 2.5f, -2f };
            float ar = F.Arm * (float)Math.PI / 180f;
            var wr = new[] { sh[0] + s * (float)Math.Cos(ar) * F.Al, sh[1] + (float)Math.Sin(ar) * F.Al };
            var tips = new List<float[]>();
            for (int i = 0; i < 3; i++)
            {
                float d = F.F[i] * (float)Math.PI / 180f;
                tips.Add(new[] { wr[0] + s * (float)Math.Cos(d) * F.Fl[i], wr[1] + (float)Math.Sin(d) * F.Fl[i] });
            }
            float[] Pull(float[] a, float[] b, float k) => new[]
            {
                PxMath.Lerp((a[0] + b[0]) / 2f, wr[0], k),
                PxMath.Lerp((a[1] + b[1]) / 2f, wr[1], k)
            };
            var hip = new[] { s * 2f, 3.5f };
            var poly = new List<float[]>
            {
                sh, wr, tips[0], Pull(tips[0], tips[1], 0.22f), tips[1],
                Pull(tips[1], tips[2], 0.22f), tips[2], Pull(tips[2], hip, 0.38f), hip
            };
            return new Wing { Sh = sh, Wr = wr, Tips = tips, Poly = poly };
        }

        private void Bat(PxCritterLib.CritterGrid g, WingFrame F)
        {
            g.Clear();
            // 双翼：膜近身处暗、前缘受光，指骨压在膜上
            foreach (float s in new[] { -1f, 1f })
            {
                var w = WingPts(F, s);
                float lead(float x, float y)
                {
                    float dx = w.Tips[0][0] - w.Wr[0], dy = w.Tips[0][1] - w.Wr[1];
                    float L2 = dx * dx + dy * dy;
                    if (L2 < 1e-9f) L2 = 1f;
                    float L = (float)Math.Sqrt(L2);
                    return Math.Abs(((x - w.Wr[0]) * dy - (y - w.Wr[1]) * dx) / L);
                }
                g.Poly(w.Poly, (x, y) =>
                {
                    float near = (float)Math.Sqrt((x - w.Sh[0]) * (x - w.Sh[0]) + (y - w.Sh[1]) * (y - w.Sh[1]));
                    if (lead(x, y) < 1.2f && F.Arm < 20f) return _c[3];
                    return near < 4.5f ? _c[1] : _c[2];
                });
                g.Line(w.Sh[0], w.Sh[1], w.Wr[0], w.Wr[1], u => _c[4]);
                foreach (var tip in w.Tips)
                    g.Line(w.Wr[0], w.Wr[1], tip[0], tip[1], u => u < 0.6f ? _c[4] : _c[3]);
                g.Set(w.Wr[0], w.Wr[1] - 1f, _c[5]);
            }
            // 身体：左上受光的毛、较浅的腹面，内耳粉红的大耳
            g.Ellipse(0f, 0.5f, 3.8f, 4.8f, (nx, ny) =>
                nx * -0.6f + ny * -0.8f > 0.45f ? _c[4]
                : nx * 0.6f + ny * 0.8f > 0.55f ? _c[2]
                : ny > 0.1f && Math.Abs(nx) < 0.5f ? _c[4] : _c[3]);
            foreach (float s in new[] { -1f, 1f })
            {
                g.Poly(new[] { new[] { s * 0.6f, -3.5f }, new[] { s * 3.6f, -9.5f }, new[] { s * 3.8f, -3f } },
                    (x, y) => s < 0f ? _c[4] : _c[3]);
                g.Line(s * 2.6f, -4f, s * 3.2f, -7.5f, u => _c[5]);
            }
            // 眼、吻部、两颗獠牙、收起的脚
            g.Set(-2f, -1f, _e[1]); g.Set(1f, -1f, _e[1]);
            g.Set(-1f, 0f, _c[1]); g.Set(0f, 0f, _c[1]);
            g.Set(-1f, 1f, _c[6]); g.Set(0f, 1f, _c[6]);
            g.Set(-2f, 5f, _c[3]); g.Set(1f, 5f, _c[3]);
            g.Outline((x, y, nx, ny) => _c[0]);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);
            int fi = FrameAt(t);
            WingFrame F = Frames[fi];
            int X = (int)Math.Round(S.X), Y = (int)Math.Round(S.Y + F.Lift);

            // 红眼沿飞行轨迹拖出一道渐隐的红光
            for (int k = 2; k <= 16; k++)
            {
                var A = At(t - (k - 1) * 0.022f);
                var B = At(t - k * 0.022f);
                float u = 1f - k / 17f;
                foreach (float ex in new[] { -1.5f, 1.5f })
                    p.GlowLine(A.X + ex, A.Y - 0.5f, B.X + ex, B.Y - 0.5f, 2.6f, _e[1], 0.16f * u);
            }

            // 夜空中漂移的月光尘粒
            PxPickupLib.Cycle(t, D, 9, _seed * 11 + 1, D, (age, L, r, i) =>
            {
                float x = r.Range(-50f, 50f) + (float)Math.Sin(age * 1.1f + r.Next() * 6f) * 3f;
                float y = r.Range(-34f, 34f) + age * r.Range(-2f, 3f);
                float tw = (float)Math.Sin(age * 2.6f + r.Next() * 6f);
                float a = Math.Min(1f, Math.Min(age * 2f, (L - age) * 2f)) * (0.4f + 0.5f * tw);
                p.Dot(x, y, tw > 0.7f ? _c[6] : _c[5], a);
                if (tw > 0.5f) p.Glow(x, y, 3f, _c[5], 0.2f * a);
            });

            // 下击那一拍，翅膀留下一拍前的半透明回声
            if (fi == 2)
            {
                Bat(_g, Frames[1]);
                _g.Recolor((x, y, c, a, tag) => PxColor.Mix(c, _c[4], 0.35f));
                _g.FillAlpha(0.35f);
                _g.Draw(p, 1f, X, Y - Frames[1].Lift + F.Lift);
            }
            Bat(_g, F);
            _g.Draw(p, 1f, X, Y);

            // 头顶与翅膀沾到月光
            p.Glow(X - 3f, Y - 6f, 10f, _c[5], 0.12f);
            foreach (float ex in new[] { -1.5f, 1.5f })
            {
                p.Glow(X + ex, Y - 0.5f, 7f, _e[1], 0.6f);
                p.Glow(X + ex, Y - 0.5f, 2.5f, _e[2], 0.5f);
            }
            p.Glow(X, Y, 22f, _e[0], 0.25f);

            // 眼睛时不时闪出星芒
            foreach (float g0 in new[] { 0.3f, 1.5f })
            {
                float k = PxMath.Wrap(t - g0, D) / 0.24f;
                if (k < 1f)
                    PxSim.Sparkle(p, X - 2f, Y - 1f, 1f + 2.5f * (float)Math.Sin(Math.PI * k), _e[3], _e[2],
                        0.4f * (float)Math.Sin(Math.PI * k));
            }
        }

        public void DrawBack(PxPainter p) { }
    }
}
