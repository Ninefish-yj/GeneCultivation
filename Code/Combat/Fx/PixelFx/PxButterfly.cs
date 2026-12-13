using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蝴蝶（上游 critters/butterfly）：幻彩蝴蝶在循环里游走，一簇簇快拍翅与展翼滑翔交替，
    /// 翅脉与斑点间抖落一串闪烁的发光磷粉。
    /// 128×88、原点 (64,44)、时长 3.2s 循环、天空背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxButterfly : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("butterfly", "蝴蝶", 128, 88, 64, 44, 3.2f, 30, "sky");

        private const float D = 3.2f;
        private static readonly float[][] Bursts = { new[] { 0f, 0.95f }, new[] { 1.5f, 2.55f } };

        private static readonly List<float[]> Fore = NewPts(0, -1, 3, -6, 8, -11, 13, -12.5f, 16.5f, -10.5f, 16.5f, -6, 13, -1.5f, 7, 1, 2, 1.5f);
        private static readonly List<float[]> Hind = NewPts(0, 1, 6, 1.5f, 11, 4, 12.5f, 8.5f, 10.5f, 12.5f, 6.5f, 13.5f, 3, 11, 0.5f, 6);
        private static readonly float[][] FSpots = { new[] { 13.2f, -10.2f }, new[] { 15.2f, -8.4f }, new[] { 14.6f, -5.6f }, new[] { 11.6f, -11.4f } };

        private static List<float[]> NewPts(params float[] v)
        {
            var list = new List<float[]>();
            for (int i = 0; i < v.Length; i += 2) list.Add(new[] { v[i], v[i + 1] });
            return list;
        }

        private readonly uint[] _c;
        private readonly uint[] _sp;
        private readonly int _seed;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-22f, -20f, 44, 40);
        private float _t;

        public PxButterfly(uint[] palette = null, uint[] spots = null, int seed = 1)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0b0f24"), PxColor.Hex("#16224f"), PxColor.Hex("#1f3f8a"), PxColor.Hex("#2f74c8"),
                PxColor.Hex("#4fb4f0"), PxColor.Hex("#a0e6ff"), PxColor.Hex("#ffffff")
            }, 7);
            _sp = PxColor.Fit(spots ?? new[]
            {
                PxColor.Hex("#3a1a08"), PxColor.Hex("#c8641a"), PxColor.Hex("#ffb43c"), PxColor.Hex("#fff0b0")
            }, 4);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private static bool Flapping(float tt)
        {
            foreach (var b in Bursts) if (tt >= b[0] && tt < b[1]) return true;
            return false;
        }

        private static float Fold(float tt)
        {
            tt = PxMath.Wrap(tt, D);
            foreach (var b in Bursts)
            {
                if (tt >= b[0] && tt < b[1])
                {
                    int n = (int)Math.Round((b[1] - b[0]) * 6.3f);
                    float ph = ((tt - b[0]) / (b[1] - b[0])) * n;
                    return 0.14f + 0.86f * (0.5f + 0.5f * (float)Math.Cos(ph * PxMath.TAU));
                }
            }
            return 1f;
        }

        private (float X, float Y, float Vx) At(float tt)
        {
            tt = PxMath.Wrap(tt, D);
            float a = (tt / D) * PxMath.TAU;
            float lift = 0f;
            foreach (var b in Bursts) lift += -3f * (float)Math.Sin(Math.PI * PxMath.Clamp((tt - b[0]) / (b[1] - b[0])));
            return (30f * (float)Math.Sin(a) + 6f * (float)Math.Sin(3f * a),
                12f * (float)Math.Sin(2f * a + 0.4f) + lift, (float)Math.Cos(a));
        }

        private static bool InPoly(IList<float[]> pts, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
            }
            return inside;
        }

        private static float EdgeDist(IList<float[]> pts, float x, float y)
        {
            float m = float.MaxValue;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                float ax = pts[j][0], ay = pts[j][1], bx = pts[i][0], by = pts[i][1];
                float dx = bx - ax, dy = by - ay;
                float L2 = dx * dx + dy * dy;
                if (L2 < 1e-9f) L2 = 1f;
                float u = PxMath.Clamp(((x - ax) * dx + (y - ay) * dy) / L2);
                m = Math.Min(m, (float)Math.Sqrt((ax + dx * u - x) * (ax + dx * u - x) + (ay + dy * u - y) * (ay + dy * u - y)));
            }
            return m;
        }

        private uint WingColor(bool hind, float u, float v)
        {
            var pts = hind ? Hind : Fore;
            float e = EdgeDist(pts, u, v);
            float r = (float)Math.Sqrt(u * u + v * v);
            float ang = (float)Math.Atan2(v, u);
            if (e < 1f) return _c[0];
            if (!hind)
            {
                if (u + v * -0.45f > 14.2f || (r > 12.5f && v < -4f))
                {
                    foreach (var s in FSpots)
                        if ((float)Math.Sqrt((u - s[0]) * (u - s[0]) + (v - s[1]) * (v - s[1])) < 0.9f) return _c[6];
                    return _c[0];
                }
            }
            else
            {
                if (e < 2f && r > 8f) return (float)Math.Sin(ang * 10f) > 0.5f ? _c[5] : _c[1];
                float d = (float)Math.Sqrt((u - 7.6f) * (u - 7.6f) + (v - 9.4f) * (v - 9.4f));
                if (d < 0.7f) return _c[6];
                if (d < 1.4f) return _c[0];
                if (d < 2.2f) return _sp[2];
            }
            var vas = hind ? new[] { 0.5f, 1.0f, 1.45f } : new[] { -1.2f, -0.75f, -0.3f };
            foreach (float va in vas)
                if (Math.Abs(ang - va) * r < 0.45f && r > 3.5f) return _c[1];
            if (r < 3f) return _c[2];
            if (r < 6f) return _c[3];
            if (!hind && e < 2.4f && v < -3f) return _c[5];
            return _c[4];
        }

        private void Butterfly(PxCritterLib.CritterGrid g, float w)
        {
            g.Clear();
            foreach (float s in new[] { -1f, 1f })
                foreach (bool hind in new[] { false, true })
                {
                    var pts = hind ? Hind : Fore;
                    g.Shade(-20f, -15f, 20f, 16f, (x, y, o) =>
                    {
                        float sx = x + 0.001f;
                        if ((sx >= 0f ? 1f : -1f) != s) return 0u;
                        float u = (Math.Abs(x) - 1f) / w, v = y;
                        if (u < 0f || !InPoly(pts, u, v)) return 0u;
                        uint c = WingColor(hind, u, v);
                        // 收拢时，翅的背光面转离光线
                        if (w < 0.5f && c != _c[0]) c = PxColor.Mix(c, _c[1], (0.5f - w) * 1.6f);
                        return c;
                    });
                }
            // 身体：绒胸、渐细腹、圆头，卷曲触角带亮梢
            g.Ellipse(0f, 0.5f, 1.6f, 2.6f, (nx, ny) => nx + ny < -0.4f ? _c[3] : _c[1]);
            for (int y = 3; y < 10; y++)
            {
                g.Set(-1f, y, y < 6 ? _c[2] : _c[1]);
                if (y < 8) g.Set(0f, y, _c[1]);
            }
            g.Set(-1f, -3f, _c[3]); g.Set(0f, -3f, _c[2]);
            g.Set(-1f, -4f, _c[2]); g.Set(0f, -4f, _c[1]);
            foreach (float s in new[] { -1f, 1f })
            {
                float tipX = s * 4f - (s > 0f ? 0f : 1f);
                g.Line(s > 0f ? 0f : -1f, -5f, tipX, -9.5f, u => _c[2]);
                g.Set(tipX, -9.5f, _c[6]);
            }
            g.Outline((x, y, nx, ny) => _c[0]);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);
            float w = Fold(t);

            // 翅上抖落的发光磷粉，下沉并闪烁熄灭
            PxPickupLib.Cycle(t, D, 56, _seed * 7 + 1, r => r.Range(1f, 1.8f), (age, L, r, i) =>
            {
                float born = PxMath.Wrap(t - age, D);
                var B = At(born);
                float k = age / L;
                if (!Flapping(born) && r.Chance(0.45f)) return;
                float x = B.X + r.Range(-9f, 9f) + (float)Math.Sin(age * 3f + i) * 1.5f;
                float y = B.Y + r.Range(-4f, 8f) + 7f * age + 3f * age * age;
                float tw = 0.5f + 0.5f * (float)Math.Sin(age * 11f + i * 2.1f);
                float a = Math.Min(1f, k * 8f) * (1f - k);
                p.Dot(x, y, tw > 0.7f ? _c[6] : r.Chance(0.3f) ? _sp[2] : _c[5], a * 1.2f);
                p.Glow(x, y, 6f, _c[4], 0.5f * a * tw);
                if (i % 9 == 0 && tw > 0.85f && k < 0.5f)
                    PxSim.Sparkle(p, x, y, 2f, _c[6], _c[5], 0.3f * a);
            });

            Butterfly(_g, w);
            _g.Draw(p, 1f, S.X, S.Y);

            // 翅面发光：展开时更亮
            p.Glow(S.X, S.Y, 38f, _c[4], 0.16f + 0.14f * w);
            p.Glow(S.X, S.Y, 12f, _c[5], 0.12f + 0.1f * w);
        }

        public void DrawBack(PxPainter p) { }
    }
}
