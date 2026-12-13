using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 悬浮冰晶（上游 src/fx/ice/ice-crystal.js 的移植）：一颗六边形棱柱冰晶在自身冷光里缓转——
    /// facet 随转向明暗，高光一闪，霜尘绕前后打转。96×100、原点 (48, 92)、时长 3s 循环。
    /// 拾取宝石配方改编自 Sprite Fusion 开源素材（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIceCrystal : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 100;
        public const int FrameOx = 48;
        public const int FrameOy = 92;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ice-crystal", "冰晶",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Tip = 0.28f;
        private static readonly float[] Light = Norm(-0.55f, -0.75f, -0.45f);

        private readonly uint[] _C;
        private readonly float _h;
        private readonly int _s;
        private float _t;

        public PxIceCrystal() : this(null, 34f, 21) { }

        public PxIceCrystal(uint[] palette, float height, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _h = height;
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private static float[] Norm(float x, float y, float z)
        {
            float l = (float)Math.Sqrt(x * x + y * y + z * z); if (l < 1e-6f) l = 1f;
            return new[] { x / l, y / l, z / l };
        }

        private sealed class Face
        {
            public List<float[]> Pts = new List<float[]>();
            public float Lit, Spec, Cx, Cy;
        }

        private static List<Face> CrystalFaces(float th, float R)
        {
            float ct = (float)Math.Cos(Tip), st = (float)Math.Sin(Tip);
            float[] P(float x, float y, float z) => new[] { x, y * ct - z * st, y * st + z * ct };
            List<float[]> Ring(float y)
            {
                var r = new List<float[]>();
                for (int k = 0; k < 6; k++)
                    r.Add(P((float)Math.Cos(th + k * PxMath.TAU / 6f) * R, y,
                             (float)Math.Sin(th + k * PxMath.TAU / 6f) * R));
                return r;
            }
            var top = Ring(-R * 0.45f);
            var bot = Ring(R * 0.45f);
            var A = P(0f, -R * 2.2f, 0f);
            var Z = P(0f, R * 1.7f, 0f);

            var tris = new List<List<float[]>>();
            for (int k = 0; k < 6; k++)
            {
                int j = (k + 1) % 6;
                tris.Add(new List<float[]> { A, top[j], top[k] });
                tris.Add(new List<float[]> { top[k], top[j], bot[j], bot[k] });
                tris.Add(new List<float[]> { bot[k], bot[j], Z });
            }

            var out_ = new List<Face>();
            foreach (var f in tris)
            {
                var a = f[0]; var b = f[1]; var c = f[2];
                var u = new[] { b[0] - a[0], b[1] - a[1], b[2] - a[2] };
                var v = new[] { c[0] - a[0], c[1] - a[1], c[2] - a[2] };
                var n = Norm(u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]);
                float cx = 0, cy = 0, cz = 0;
                foreach (var q in f) { cx += q[0]; cy += q[1]; cz += q[2]; }
                cx /= f.Count; cy /= f.Count; cz /= f.Count;
                if (n[0] * cx + n[1] * cy + n[2] * cz < 0) { n[0] = -n[0]; n[1] = -n[1]; n[2] = -n[2]; }
                if (n[2] >= -0.02f) continue;
                float lit = Math.Max(0f, n[0] * Light[0] + n[1] * Light[1] + n[2] * Light[2]);
                var h = Norm(Light[0], Light[1], Light[2] - 1f);
                float spec = Math.Max(0f, n[0] * h[0] + n[1] * h[1] + n[2] * h[2]);
                var face = new Face { Lit = lit, Spec = spec, Cx = cx, Cy = cy };
                foreach (var q in f) face.Pts.Add(new[] { q[0], q[1] });
                out_.Add(face);
            }
            return out_;
        }

        private static List<float[]> HullOf(List<float[]> pts)
        {
            var p = new List<float[]>(pts);
            p.Sort((a, b) => a[0] == b[0] ? a[1].CompareTo(b[1]) : a[0].CompareTo(b[0]));
            Func<float[], float[], float[], float> cross = (o, a, b) =>
                (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
            var lo = new List<float[]>(); var hi = new List<float[]>();
            foreach (var q in p)
            {
                while (lo.Count >= 2 && cross(lo[lo.Count - 2], lo[lo.Count - 1], q) <= 0) lo.RemoveAt(lo.Count - 1);
                lo.Add(q);
            }
            p.Reverse();
            foreach (var q in p)
            {
                while (hi.Count >= 2 && cross(hi[hi.Count - 2], hi[hi.Count - 1], q) <= 0) hi.RemoveAt(hi.Count - 1);
                hi.Add(q);
            }
            var res = new List<float[]>();
            for (int i = 0; i < lo.Count - 1; i++) res.Add(lo[i]);
            for (int i = 0; i < hi.Count - 1; i++) res.Add(hi[i]);
            return res;
        }

        private void Motes(PxPainter p, float Y, bool front)
        {
            var C = _C;
            PxIceLib.Cycle(_t, D, 16, _s, g => g.Range(1.6f, 2.6f), (age, life, r, i) =>
            {
                float th = r.Range(0f, PxMath.TAU) + age * r.Range(1.6f, 2.6f);
                float R = r.Range(14f, 22f);
                float y = Y + r.Range(-14f, 12f) - age * r.Range(3f, 7f);
                float s = (float)Math.Sin(th), k = age / life;
                if (s >= 0 != front) return;
                float x = (float)Math.Cos(th) * R, yy = y + s * R * 0.3f;
                float a = Math.Min(1f, age / 0.2f) * (k > 0.75f ? (1f - k) / 0.25f : 1f);
                if (front)
                {
                    p.Dot(x, yy, i % 4 == 0 ? PxColor.White : C[6], a);
                    if (i % 4 == 0)
                    {
                        p.Dot(x + 1f, yy, C[5], a); p.Dot(x - 1f, yy, C[5], a);
                        p.Dot(x, yy + 1f, C[5], a); p.Dot(x, yy - 1f, C[5], a);
                    }
                    p.Glow(x, yy, 4f, C[5], 0.3f * a);
                }
                else p.Dot(x, yy, C[4], a * 0.9f);
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _C;
            float ph = _t / D, bob = (float)Math.Sin(PxMath.TAU * ph) * 2.5f, Y = -_h + bob;
            float s = 1f - bob / 12f, rx = 11f * s;
            for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
            {
                float f = 1f - (x / rx) * (x / rx);
                p.Blend(x + 0.5f, 0f, C[0], 0.65f * f);
                if (Math.Abs(x) < rx * 0.6f) p.Blend(x + 0.5f, 1f, C[0], 0.4f * f);
            }
            p.Glow(0f, -1f, 24f, C[4], 0.2f + 0.05f * (float)Math.Sin(PxMath.TAU * ph * 2f));
            Motes(p, Y, false);
        }

        public void Draw(PxPainter p)
        {
            var C = _C;
            float ph = _t / D, bob = (float)Math.Sin(PxMath.TAU * ph) * 2.5f, Y = -_h + bob, R = 8f;
            p.Glow(0f, Y, 34f, C[3], 0.26f);
            p.Glow(0f, Y, 14f, C[5], 0.18f + 0.08f * (float)Math.Sin(PxMath.TAU * ph * 3f));

            var faces = CrystalFaces(PxMath.TAU / 6f * ph, R);
            var all = new List<float[]>();
            foreach (var f in faces) foreach (var q in f.Pts) all.Add(q);
            var hull = HullOf(all);
            float mx = 0, my = 0;
            foreach (var q in hull) { mx += q[0]; my += q[1]; }
            mx /= hull.Count; my /= hull.Count;
            var rim = new List<float[]>();
            foreach (var q in hull)
            {
                float d = (float)Math.Sqrt((q[0] - mx) * (q[0] - mx) + (q[1] - my) * (q[1] - my)); if (d < 1e-6f) d = 1f;
                rim.Add(new[] { q[0] + (q[0] - mx) / d * 1.2f, q[1] + Y + (q[1] - my) / d * 1.2f });
            }
            PxIceLib.PolySolid(p, rim, C[1]);

            foreach (var f in faces)
            {
                var c = f.Spec > 0.985f ? PxColor.White
                    : C[PxMath.ClampInt((int)Math.Round(1f + (float)Math.Pow(f.Lit, 1.4f) * 6.6f), 1, 7)];
                var pts = new List<float[]>();
                foreach (var q in f.Pts) pts.Add(new[] { q[0], q[1] + Y });
                PxIceLib.PolySolid(p, pts, c);
            }

            foreach (var f in faces)
                for (int i = 0; i < f.Pts.Count; i++)
                {
                    var x0 = f.Pts[i]; var x1 = f.Pts[(i + 1) % f.Pts.Count];
                    p.Line(x0[0], x0[1] + Y, x1[0], x1[1] + Y,
                        f.Lit > 0.6f ? C[7] : f.Lit > 0.3f ? C[6] : C[4]);
                }

            foreach (var f in faces)
                if (f.Spec > 0.96f)
                    PxSim.Sparkle(p, f.Cx, f.Cy + Y, (float)Math.Round(2 + (f.Spec - 0.96f) * 150f), C[6], C[4], 0.5f);

            float g = (ph * 2f) % 1f;
            if (g < 0.12f)
                PxSim.Sparkle(p, 0f, Y - R * 2.2f * (float)Math.Cos(Tip),
                    (float)Math.Round(5f * (float)Math.Sin(g / 0.12f * Math.PI)), C[6], C[4], 0.6f);

            Motes(p, Y, true);
        }
    }
}
