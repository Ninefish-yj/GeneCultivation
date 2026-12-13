using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 电弧（每帧重打的分叉闪电，晕-体-芯着墨）、闪动与落地溅火花改编自 Sprite Fusion 开源闪电与能量球
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 特斯拉线圈（上游 lightning/tesla-coil）：钢环下的铜线圈成组抛出分叉电弧，偶尔劈到地面溅起火花，
    /// 照亮金属与地面。2.4s 循环，224×136，原点 (112,120)。纯特效本体，无角色依赖。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTeslaCoil : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "tesla-coil", "特斯拉线圈", 224, 136, 112, 120, 2.4f, 30, "ground");

        private const int FPS = 30;
        private const int N = 72;
        private const float P = N / (float)FPS;
        private const float TY = -57f;
        private const float RR = 12f;
        private const float TR = 3.6f;
        private const float SY = 0.45f;
        private const float CTOP = -50f;
        private const float CBOT = -12f;

        private static readonly uint[] Iron =
        {
            PxColor.Hex("#120f18"), PxColor.Hex("#1e1a27"), PxColor.Hex("#2c2637"),
            PxColor.Hex("#3f374d"), PxColor.Hex("#5a5068")
        };
        private static readonly uint Ash = PxColor.Hex("#5b5566");
        private static readonly float[] Fl = { 1f, 0.7f, 0.95f, 0.55f, 0.85f, 0.45f, 0.7f, 0.35f };

        private readonly uint[] _c;
        private readonly uint[] _cu;
        private readonly uint[] _st;
        private readonly uint[] _s;
        private readonly int _seed;
        private readonly List<Arc> _arcs = new List<Arc>();
        private readonly List<Strike> _strikes = new List<Strike>();
        private float _t;

        private sealed class Arc
        {
            public int F0, Len, Side;
            public bool Front;
            public float Phi, Th0, Th1, L;
        }

        private sealed class Strike { public int F0, Side; public float X, Phi; }

        public PxTeslaCoil() : this(null, null, null, null, 4) { }

        public PxTeslaCoil(uint[] palette = null, uint[] sparks = null, uint[] copper = null,
            uint[] steel = null, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _cu = PxColor.Fit(copper ?? new[]
            {
                PxColor.Hex("#2a120c"), PxColor.Hex("#5a2814"), PxColor.Hex("#8e4a1e"),
                PxColor.Hex("#c4772f"), PxColor.Hex("#eaa65a"), PxColor.Hex("#ffd9a0")
            }, 6);
            _st = PxColor.Fit(steel ?? new[]
            {
                PxColor.Hex("#0f121c"), PxColor.Hex("#1f2433"), PxColor.Hex("#353d52"),
                PxColor.Hex("#556078"), PxColor.Hex("#7f8ba3"), PxColor.Hex("#b8c3d6"),
                PxColor.Hex("#f2f6ff")
            }, 7);
            _seed = seed;
            Plan();
        }

        private void Plan()
        {
            var r = PxLightningLib.RngOf(_seed, 1);
            int[][] volleys = { new[] { 2, 3 }, new[] { 20, 3 }, new[] { 30, 1 }, new[] { 38, 3 }, new[] { 56, 3 }, new[] { 66, 1 } };
            foreach (var v in volleys)
            {
                int n = v[1] + r.Int(0, 1);
                for (int j = 0; j < n; j++)
                {
                    int side = r.Chance(0.5f) ? 1 : -1;
                    bool front = r.Chance(0.55f);
                    float a = r.Range(0.15f, 1.1f);
                    float phi = side > 0 ? (front ? a : -a) : (front ? (float)Math.PI - a : (float)Math.PI + a);
                    _arcs.Add(new Arc
                    {
                        F0 = (v[0] + j * r.Int(2, 4)) % N,
                        Len = r.Int(3, 7),
                        Side = side,
                        Front = front,
                        Phi = phi,
                        Th0 = r.Range(-1.15f, 0.35f),
                        Th1 = 0f,
                        L = r.Range(24f, 52f)
                    });
                    _arcs[_arcs.Count - 1].Th1 = _arcs[_arcs.Count - 1].Th0 + r.Range(-0.6f, 0.6f);
                }
            }
            foreach (var st in new[] { new[] { 14, 1 }, new[] { 47, -1 } })
            {
                int side = st[1];
                _strikes.Add(new Strike
                {
                    F0 = st[0],
                    Side = side,
                    X = side * r.Range(38f, 56f),
                    Phi = side > 0 ? 0.4f : (float)Math.PI - 0.4f
                });
            }
        }

        private int AgeOf(int f, int f0) { return (f - f0 % N + N) % N; }

        private float[] Root(float phi, float up = 0f)
        {
            return new[]
            {
                (float)Math.Cos(phi) * (RR + TR * 0.6f),
                TY + (float)Math.Sin(phi) * RR * SY - up
            };
        }

        public void Update(float dt) { _t += dt; }

        private void DrawCoil(PxPainter p, float[] lit)
        {
            int n = _cu.Length;
            p.Shade(-14, -8, 14, 0, (x, y, o) =>
            {
                if (x < -13 || x > 13 || y < -7) return;
                int edge = x < -12 ? 2 : x > 12 ? 0 : 1;
                o.C = y < -6 ? Iron[4] : y < -5 ? Iron[3] : y > -1 ? Iron[0]
                    : Iron[edge + 1 > 2 ? 2 : edge + (y < -3 ? 1 : 0)];
            });
            p.Px(-10, -4, Iron[4]); p.Px(10, -4, Iron[4]);
            p.Px(-10, -3, Iron[0]); p.Px(10, -3, Iron[0]);

            Action<float, bool> turn = (y, front) =>
            {
                for (float a = 0; a < PxMath.TAU; a += 0.04f)
                {
                    if ((Math.Sin(a) >= 0) != front) continue;
                    float x = (float)Math.Cos(a) * 10f;
                    float yy = y + (float)Math.Sin(a) * 2.2f;
                    float l = 0.5f - 0.4f * (float)Math.Cos(a) + (front ? 0.25f : -0.2f);
                    p.Px(x, yy, _cu[PxMath.ClampInt((int)Math.Round(l * (n - 1)), 0, n - 1)]);
                    p.Px(x, yy + 1, _cu[PxMath.ClampInt((int)Math.Round(l * (n - 1)) - 2, 0, n - 1)]);
                }
            };
            turn(-10.5f, false);
            turn(-13.5f, false);

            p.Shade(-6, CTOP, 6, CBOT, (x, y, o) =>
            {
                if (x < -5 || x > 5) return;
                float u = (x + 5.5f) / 11f;
                float nx = u * 2f - 1f;
                bool wire = ((int)Math.Floor(y) & 1) == 0;
                float l = 0.62f - 0.55f * nx - 0.35f * nx * nx
                    + (Math.Abs(nx + 0.35f) < 0.12f ? 0.3f : 0f);
                if (!wire) l -= 0.32f;
                o.C = _cu[PxMath.ClampInt((int)Math.Round(l * (n - 1)), 0, n - 1)];
                if (wire && ((nx < -0.75f && lit[0] > 0.25f) || (nx > 0.75f && lit[1] > 0.25f)))
                    o.C = nx < 0 ? (lit[0] > 0.6f ? _c[6] : _c[4]) : lit[1] > 0.6f ? _c[6] : _c[4];
            });
            p.Line(-5, CTOP - 1, 5, CTOP - 1, Iron[3]);
            p.Line(-4, CTOP - 2, 4, CTOP - 2, Iron[2]);
            turn(-10.5f, true);
            turn(-13.5f, true);
        }

        // 圆环法线预计算（等价上游 torusMap）
        private static TorusMap _torus;
        private sealed class TorusMap
        {
            public int X0, Y0, W, H;
            public float[] Z, N;
            public float Ca, Sa;
        }

        private TorusMap Torus()
        {
            if (_torus != null) return _torus;
            float sa = SY, ca = (float)Math.Sqrt(1 - sa * sa);
            int x0 = -(int)Math.Ceiling(RR + TR) - 1;
            int y0 = (int)Math.Floor(TY - RR * SY - TR) - 2;
            int w = 2 * -x0 + 2;
            int h = (int)Math.Ceiling(TY + RR * SY + TR) + 3 - y0;
            var z = new float[w * h];
            for (int i = 0; i < z.Length; i++) z[i] = -1e9f;
            var n = new float[w * h * 3];
            for (int i = 0; i < 480; i++)
            {
                float phi = (i / 480f) * PxMath.TAU;
                float cp = (float)Math.Cos(phi), sp = (float)Math.Sin(phi);
                for (int j = 0; j < 96; j++)
                {
                    float psi = (j / 96f) * PxMath.TAU;
                    float cs = (float)Math.Cos(psi), ss = (float)Math.Sin(psi);
                    float rr = RR + TR * cs;
                    float X = rr * cp, Y = TR * ss, Z = rr * sp;
                    int px = (int)Math.Floor(X) - x0;
                    int py = (int)Math.Floor(TY - Y * ca + Z * sa) - y0;
                    float d = Z * ca + Y * sa;
                    if (px < 0 || py < 0 || px >= w || py >= h) continue;
                    int k = py * w + px;
                    if (d > z[k])
                    {
                        z[k] = d;
                        n[k * 3] = cs * cp; n[k * 3 + 1] = ss; n[k * 3 + 2] = cs * sp;
                    }
                }
            }
            _torus = new TorusMap { X0 = x0, Y0 = y0, W = w, H = h, Z = z, N = n, Ca = ca, Sa = sa };
            return _torus;
        }

        private static float[] Norm(float x, float y, float z)
        {
            float l = (float)Math.Sqrt(x * x + y * y + z * z);
            return new[] { x / l, y / l, z / l };
        }

        private void DrawTorus(PxPainter p, float[] lit)
        {
            var T = Torus();
            int m = _st.Length;
            var KEY = Norm(-0.55f, 0.75f, 0.45f);
            var HALF = Norm(KEY[0], KEY[1] + T.Sa, KEY[2] + T.Ca);
            Func<int, int, bool> on = (x, y) => x >= 0 && y >= 0 && x < T.W && y < T.H && T.Z[y * T.W + x] > -1e8f;
            for (int y = 0; y < T.H; y++)
                for (int x = 0; x < T.W; x++)
                {
                    int k = y * T.W + x;
                    if (T.Z[k] < -1e8f) continue;
                    float nx = T.N[k * 3], ny = T.N[k * 3 + 1], nz = T.N[k * 3 + 2];
                    float dif = Math.Max(0f, nx * KEY[0] + ny * KEY[1] + nz * KEY[2]);
                    float spec = (float)Math.Pow(Math.Max(0f, nx * HALF[0] + ny * HALF[1] + nz * HALF[2]), 28);
                    float inner = nx * (x + T.X0 + 0.5f) + nz * 0 < 0 && Math.Abs(x + T.X0 + 0.5f) < RR ? 0.75f : 1f;
                    uint c = spec > 0.55f ? _st[m - 1]
                        : _st[PxMath.ClampInt((int)Math.Floor((0.12f + 0.8f * dif * inner + spec) * (m - 1.01f)), 0, m - 2)];
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float l = lit[s > 0 ? 1 : 0];
                        float r = Math.Max(0f, s * nx * 0.85f + ny * 0.25f + nz * 0.45f) * Math.Min(1f, l);
                        if (r > 0.88f) c = _c[6];
                        else if (r > 0.62f) c = PxColor.Mix(c, _c[5], 0.6f);
                        else if (r > 0.38f) c = PxColor.Mix(c, _c[4], 0.3f);
                    }
                    if (!on(x, y + 1) && ny < 0.3f) c = _st[0];
                    p.Px(x + T.X0, y + T.Y0, c);
                }
        }

        private void DrawArc(PxPainter p, Arc a, int age)
        {
            float u = age / Math.Max(1, a.Len - 1);
            float th = a.Th0 + (a.Th1 - a.Th0) * PxMath.OutQuad(u);
            float ang = a.Side > 0 ? th : (float)Math.PI - th;
            var root = Root(a.Phi);
            float L = a.L * (age == 0 ? 0.75f : 1f);
            var r = PxLightningLib.RngOf(_seed, 21, a.F0, (int)Math.Floor(_t * FPS + 1e-6f));
            var bolt = PxLightningLib.Zigzag(r, root[0], root[1],
                root[0] + (float)Math.Cos(ang) * L, root[1] + (float)Math.Sin(ang) * L, 0.32f, 0.75f);
            PxLightningLib.Stroke(p, bolt, Fl[age], _c, 0.6f, new PxStrokeOpts { Light = 0.4f });
            p.Glow(root[0], root[1], 10f, _c[5], 0.5f * Fl[age]);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            int f = (int)Math.Floor(_t * FPS + 1e-6f) % N;
            var lit = new[] { 0f, 0f };

            List<Arc> live = new List<Arc>();
            foreach (var a in _arcs)
            {
                int age = AgeOf(f, a.F0);
                if (age < a.Len) { live.Add(a); lit[a.Side > 0 ? 1 : 0] += Fl[age] * 0.6f; }
            }
            foreach (var s in _strikes)
            {
                int age = AgeOf(f, s.F0);
                if (age < 6) lit[s.Side > 0 ? 1 : 0] += 1f;
            }
            float act = Math.Min(1f, (lit[0] + lit[1]) * 0.5f);

            // 地面：线圈下的冷光池，落地处焦痕与烟
            p.Glow(0, -10, 58f, _c[3], 0.14f + 0.25f * act);
            p.Ellipse(0, 0.5f, 15f, 1.6f, Iron[0]);
            foreach (var s in _strikes)
            {
                float age = PxMath.Wrap(_t - s.F0 / FPS, P);
                PxLightningLib.Scorch(p, s.X, 0, 7, (float)Math.Pow(PxMath.Clamp(1f - age / 1.1f), 1.3f),
                    1f - PxMath.Clamp((age - 1.4f) / 0.6f));
                for (int j = 0; j < 2; j++)
                {
                    float u = (age - 0.12f - j * 0.18f) / 1.2f;
                    if (u > 0 && u < 1)
                        PxLightningLib.Puff(p, s.X + (j == 1 ? 3 : -2) + u * 5f * s.Side,
                            -3f - u * 16f - j * 2, 2.6f + j, u, PxColor.Mix(Ash, _c[2], 0.3f));
                }
            }

            foreach (var a in live) if (!a.Front) DrawArc(p, a, AgeOf(f, a.F0));
            DrawCoil(p, lit);
            DrawTorus(p, lit);

            // 电晕：爬在环上的淡紫绒
            var rc = PxLightningLib.RngOf(_seed, 9, f);
            for (int i = 0; i < 6; i++)
            {
                float phi = rc.Range(0f, PxMath.TAU);
                float d = rc.Range(1f, 3f);
                float x = (float)Math.Cos(phi) * (RR + TR + d);
                float y = TY + (float)Math.Sin(phi) * (RR * SY + TR + d * 0.7f);
                p.Px(x, y, rc.Chance(0.3f) ? _c[5] : _c[3]);
                if (rc.Chance(0.4f)) p.Px(x + (float)Math.Cos(phi), y + (float)Math.Sin(phi) * 0.6f, _c[2]);
                p.Glow(x, y, 4f, _c[3], 0.3f);
            }
            // 刷状放电：每帧从 rim 嘶出的短流注
            for (int i = 0; i < 2; i++)
            {
                float phi = rc.Range(0f, PxMath.TAU);
                float x0 = (float)Math.Cos(phi) * (RR + TR * 0.8f);
                float y0 = TY + (float)Math.Sin(phi) * (RR * SY + TR * 0.6f);
                float a = (float)Math.Atan2((float)Math.Sin(phi) * 0.6f - 0.5f, (float)Math.Cos(phi))
                    + rc.Range(-0.5f, 0.5f);
                float l = rc.Range(4f, 10f);
                var brush = PxLightningLib.Zigzag(rc, x0, y0,
                    x0 + (float)Math.Cos(a) * l, y0 + (float)Math.Sin(a) * l, 0.4f, 0.4f);
                PxLightningLib.Crackle(p, brush, rc.Range(0.35f, 0.65f), _c, 0.3f);
            }
            p.Glow(0, TY, 34f, _c[3], 0.18f + 0.3f * act);
            foreach (var a in live) if (a.Front) DrawArc(p, a, AgeOf(f, a.F0));

            // 落地闪电：整道闪电、落地闪光、抛起并弹跳的火花
            foreach (var s in _strikes)
            {
                int age = AgeOf(f, s.F0);
                if (age < 6)
                {
                    float k = new[] { 1f, 0.75f, 1f, 0.6f, 0.85f, 0.4f }[age];
                    var root = Root(s.Phi, -2f);
                    var r = PxLightningLib.RngOf(_seed, 41, s.F0, f);
                    var bolt = PxLightningLib.Zigzag(r, root[0], root[1], s.X, 0, 0.22f, 0.55f);
                    PxLightningLib.Stroke(p, bolt, k, _c, age == 0 ? 0.95f : 0.8f,
                        new PxStrokeOpts { Hero = age == 0 });
                    p.Circle(s.X, -1, 3f * k + 1.5f, _c[2]);
                    p.Circle(s.X, -1, 3f * k + 0.5f, _c[5]);
                    p.Circle(s.X, -1, 2f * k, PxColor.White);
                    p.Glow(s.X, -10, 40f, _c[4], 0.55f * k);
                    p.Glow(s.X, -3, 12f, _c[6], 0.5f * k);
                    if (age < 2) p.Glow(0, -50, 120f, _c[3], 0.25f * k);
                }
                float st = PxMath.Wrap(_t - s.F0 / FPS, P);
                for (int j = 0; j < 18; j++)
                {
                    var r = PxLightningLib.RngOf(_seed, 51, s.F0, j);
                    float life = r.Range(0.3f, 0.65f);
                    if (st >= life) continue;
                    float a = -PxMath.PI / 2f + r.Range(-1.3f, 1.3f);
                    float sp = r.Range(50f, 190f);
                    var pos = PxLightningLib.Flight(s.X, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, st, floor: 0f);
                    PxLightningLib.Spark(p, pos[0], pos[1], pos[2], pos[3], 1f - st / life, _s);
                }
            }

            // 电弧顶端击出时甩下的火花
            foreach (var a in _arcs)
            {
                float age = PxMath.Wrap(_t - a.F0 / FPS, P);
                float ang = a.Side > 0 ? a.Th0 : (float)Math.PI - a.Th0;
                var root = Root(a.Phi);
                for (int j = 0; j < 3; j++)
                {
                    var r = PxLightningLib.RngOf(_seed, 61, a.F0, j);
                    float life = r.Range(0.15f, 0.35f);
                    if (age >= life) continue;
                    float tx = root[0] + (float)Math.Cos(ang) * a.L * 0.75f;
                    float ty = root[1] + (float)Math.Sin(ang) * a.L * 0.75f;
                    float b = ang + r.Range(-0.9f, 0.9f);
                    float sp = r.Range(50f, 150f);
                    var pos = PxLightningLib.Flight(tx, ty, (float)Math.Cos(b) * sp, (float)Math.Sin(b) * sp, age, floor: 0f);
                    PxLightningLib.Spark(p, pos[0], pos[1], pos[2], pos[3], 1f - age / life, _s);
                }
            }
        }
    }
}
