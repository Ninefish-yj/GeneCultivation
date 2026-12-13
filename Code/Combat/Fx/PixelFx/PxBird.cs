using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 歌鸟（上游 critters/bird）：原地悬停——拍翅的一簇拍击把身体抬起，展开翅膀滑翔，尾巴张开，
    /// 一根松脱的羽毛摇摇晃晃飘出画面。
    /// 112×80、原点 (56,40)、时长 2.4s 循环、天空背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBird : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("bird", "歌鸟", 112, 80, 56, 40, 2.4f, 30, "sky");

        private const float D = 2.4f;
        private const int Flaps = 4;
        private const float Glide = 1.5f;
        private static readonly float[] SH = { 1f, -2f };
        private static readonly uint Beak = PxColor.Hex("#f0b030");
        private static readonly uint BeakD = PxColor.Hex("#a86a18");

        private sealed class WingPose
        {
            public List<float[]> Pts;
            public bool Down;
            public float U;
        }

        private static readonly List<float[]> PoseUp = NewPts(0, 0, -1, -8, -5, -15, -8, -13.5f, -10.5f, -10.5f, -11, -7, -9, -3, -6, 1);
        private static readonly List<float[]> PoseMid = NewPts(0, 0, -3, -2.5f, -9, -2.5f, -10.5f, -0.5f, -10, 1.2f, -8.5f, 2, -7, 2.2f, -5, 2);
        private static readonly List<float[]> PoseDown = NewPts(0, 0, -1, 6, -3.5f, 12, -6, 11, -7.5f, 8.5f, -8, 6, -7, 3, -5, 2);
        private static readonly List<float[]> PoseFold = NewPts(0, 0, -3, -4, -10, -5.5f, -11, -4, -10, -2.5f, -8.5f, -1, -7, 0.5f, -5, 1.5f);
        private static readonly List<float[]> PoseGlide = NewPts(0, 0, -2, -5, -7, -10, -10, -9, -12, -6.5f, -11.5f, -3.5f, -9, -1, -6, 1);

        private static List<float[]> NewPts(params float[] v)
        {
            var list = new List<float[]>();
            for (int i = 0; i < v.Length; i += 2) list.Add(new[] { v[i], v[i + 1] });
            return list;
        }

        private static List<float[]> MixPose(List<float[]> a, List<float[]> b, float u)
        {
            var r = new List<float[]>();
            for (int i = 0; i < a.Count; i++)
                r.Add(new[] { PxMath.Lerp(a[i][0], b[i][0], u), PxMath.Lerp(a[i][1], b[i][1], u) });
            return r;
        }

        private readonly uint[] _c;
        private readonly uint[] _br;
        private readonly int _seed;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-26f, -26f, 52, 46);
        private float _t;

        public PxBird(uint[] palette = null, uint[] breast = null, int seed = 1)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0a0e1e"), PxColor.Hex("#18244a"), PxColor.Hex("#24407a"), PxColor.Hex("#3466aa"),
                PxColor.Hex("#5a94d4"), PxColor.Hex("#9cc8f0"), PxColor.Hex("#eaf6ff")
            }, 7);
            _br = PxColor.Fit(breast ?? new[]
            {
                PxColor.Hex("#4a1a0e"), PxColor.Hex("#a8441c"), PxColor.Hex("#e8783a"), PxColor.Hex("#ffb070")
            }, 4);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private WingPose Wing(float tt)
        {
            tt = PxMath.Wrap(tt, D);
            if (tt < Glide)
            {
                float u = ((tt / Glide) * Flaps) % 1f;
                if (u < 0.4f)
                {
                    float k = PxCritterLib.EaseInOutSine(u / 0.4f);
                    return new WingPose
                    {
                        Pts = k < 0.5f ? MixPose(PoseUp, PoseMid, k * 2f) : MixPose(PoseMid, PoseDown, k * 2f - 1f),
                        Down = true, U = u
                    };
                }
                float k2 = PxCritterLib.EaseInOutSine((u - 0.4f) / 0.6f);
                return new WingPose
                {
                    Pts = k2 < 0.5f ? MixPose(PoseDown, PoseFold, k2 * 2f) : MixPose(PoseFold, PoseUp, k2 * 2f - 1f),
                    Down = false, U = u
                };
            }
            float g = (tt - Glide) / (D - Glide);
            float into = PxMath.Smooth(0f, 0.15f, g), outp = PxMath.Smooth(0.85f, 1f, g);
            return new WingPose { Pts = MixPose(MixPose(PoseUp, PoseGlide, into), PoseUp, outp), Down = false, U = 0f };
        }

        private float Lift(float tt)
        {
            tt = PxMath.Wrap(tt, D);
            float y = 0f;
            for (int k = 0; k < 6; k++) if (Wing(tt - k * 0.02f).Down) y -= 0.45f;
            if (tt >= Glide) y += 2.2f * (float)Math.Sin(Math.PI * ((tt - Glide) / (D - Glide)));
            return y + 1.2f;
        }

        private static List<float[]> WingPts(WingPose w, bool far)
        {
            var r = new List<float[]>();
            foreach (var pt in w.Pts)
                r.Add(new[] { SH[0] + pt[0] - (far ? 1f : 0f), SH[1] + pt[1] * (far ? 0.85f : 1f) - (far ? 1f : 0f) });
            return r;
        }

        private void Bird(PxCritterLib.CritterGrid g, WingPose w)
        {
            g.Clear();
            // 远翅：在身体后面、压暗
            g.Poly(WingPts(w, true), (x, y) => _c[1]);
            // 尾巴：刹车抬身时三根尾羽张开
            float tf = 0.25f + 0.35f * (float)Math.Sin((_t / D) * PxMath.TAU * 2f);
            for (int i = 0; i < 3; i++)
            {
                float a = (float)Math.PI + (i - 1) * tf * 0.5f + 0.1f;
                float L = 9f - Math.Abs(i - 1);
                g.Poly(new[]
                {
                    new[] { -7f, -2.4f },
                    new[] { -7f + (float)Math.Cos(a) * L, -1f + (float)Math.Sin(a) * L - 1.2f },
                    new[] { -7f + (float)Math.Cos(a) * L, -1f + (float)Math.Sin(a) * L + 1.2f },
                    new[] { -7f, 0.6f }
                }, (x, y) => i == 0 ? _c[3] : _c[2]);
            }
            // 身体与头：蓝色背上方受光、锈色胸、浅腹
            bool InBody(float x, float y) => ((x + 1) / 8.5f) * ((x + 1) / 8.5f) + (y / 5.2f) * (y / 5.2f) <= 1f
                || (x - 6.5f) * (x - 6.5f) + (y + 3f) * (y + 3f) <= 4.6f * 4.6f;
            g.Shade(-10f, -9f, 12f, 6f, (x, y, o) =>
            {
                if (!InBody(x, y)) return 0u;
                bool top = !InBody(x, y - 2.2f), under = !InBody(x + 0.5f, y + 1.6f);
                if (y > -0.5f && x > -2.5f) return under ? _br[1] : x > 3f && y < 2f ? _br[3] : _br[2];
                if (y > 1.5f) return under ? _c[4] : _c[5];
                return top ? (x > 2f ? _c[5] : _c[4]) : y < -3.5f && x > 3f ? _c[4] : _c[3];
            });
            // 喙、带高光的眼、深色头冠纹
            g.Poly(new[] { new[] { 10.5f, -4.5f }, new[] { 14.5f, -3f }, new[] { 10.5f, -2f } },
                (x, y) => y < -3f ? Beak : BeakD);
            g.Set(8f, -4f, _c[0]); g.Set(8f, -5f, _c[6]); g.Set(9f, -4f, _c[0]);
            g.Line(5f, -7f, 9f, -6.5f, u => _c[2]);
            // 近翅：前缘受光，飞羽在腕处散开
            var wp = WingPts(w, false);
            float edge(float x, float y)
            {
                float m = float.MaxValue;
                for (int i = 1; i < 3; i++)
                {
                    float ax = wp[i - 1][0], ay = wp[i - 1][1], dx = wp[i][0] - ax, dy = wp[i][1] - ay;
                    float L2 = dx * dx + dy * dy;
                    if (L2 < 1e-9f) L2 = 1f;
                    float u = PxMath.Clamp(((x - ax) * dx + (y - ay) * dy) / L2);
                    m = Math.Min(m, (float)Math.Sqrt((ax + dx * u - x) * (ax + dx * u - x) + (ay + dy * u - y) * (ay + dy * u - y)));
                }
                return m;
            }
            g.Poly(wp, (x, y) =>
            {
                float d = edge(x, y);
                return d < 1.2f ? _c[5] : d < 3f ? _c[4] : _c[3];
            });
            for (int i = 3; i < 7; i++)
                g.Line(wp[1][0], wp[1][1], PxMath.Lerp(wp[1][0], wp[i][0], 0.92f), PxMath.Lerp(wp[1][1], wp[i][1], 0.92f), u => _c[2]);
            g.Outline((x, y, nx, ny) => _c[0]);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var w = Wing(t);
            float y = Lift(t);

            // 下击时，一拍前的翅膀回声糊住这一拍
            if (w.Down && w.U > 0.1f)
            {
                float s = t - 0.05f;
                var ws = Wing(s);
                _g.Clear();
                _g.Poly(WingPts(ws, false), (x, y) => _c[6]);
                _g.FillAlpha(0.42f);
                _g.Draw(p, 1f, 0f, (float)Math.Round(Lift(s)));
            }
            Bird(_g, w);
            _g.Draw(p, 1f, 0f, (float)Math.Round(y));

            // 一根松脱的羽毛摇摇晃晃飘出画面
            float fa = PxMath.Wrap(t - 0.45f, D);
            if (fa < 1.8f)
            {
                float fx = -6f - 14f * fa - 3f * (float)Math.Sin(fa * 5f);
                float fy = 4f + 9f * fa + 1.5f * (float)Math.Cos(fa * 5f) * fa;
                float rock = (float)Math.Sin(fa * 5f) * 0.8f;
                float a = Math.Min(1f, (1.8f - fa) * 2f);
                for (int i = -2; i <= 2; i++)
                    p.Dot(fx + i * (float)Math.Cos(rock), fy + i * (float)Math.Sin(rock) * 0.8f, i < 0 ? _c[5] : _c[4], a);
                p.Dot(fx + 2.6f * (float)Math.Cos(rock), fy + 2.6f * (float)Math.Sin(rock) * 0.8f, _c[3], a);
            }
            // 背上一点月光
            p.Glow(2f, y - 6f, 16f, _c[5], 0.12f);
        }

        public void DrawBack(PxPainter p) { }
    }
}
