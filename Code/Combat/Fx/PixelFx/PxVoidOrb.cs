using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 虚空之眼（上游 shadow/void-orb）：黑球悬在空中，一圈淡边沿缘游走；暗旋涡卷入，光尘与光痕被拉进去，
    /// 光在它边缘弯折。168×160、原点 (84,150)、时长 3.2s 循环、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxVoidOrb : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("void-orb", "虚空之眼", 168, 160, 84, 150, 3.2f, 30, "ground");

        private const float Y = -62f, R = 12f, VR = 48f, GAP = R + 9f, E = R + 4.5f;
        private const float D = 3.2f, ARMS = 3f, K = 7f;
        private const int SEED = 5;

        private static readonly float[] GULPS = { 0.2f, 0.68f };

        private sealed class Source
        {
            public float Cx, Cy, Rho, S, Sy;
            public int N; public float Ph;
        }

        private static readonly Source[] SOURCES =
        {
            new Source { Cx = 0, Cy = 0, Rho = 6, N = 1, Ph = 0, S = 2.6f, Sy = 0.75f },
            new Source { Cx = 1, Cy = -1, Rho = 8, N = -1, Ph = 2.2f, S = 2f, Sy = 0.6f },
            new Source { Cx = 18, Cy = -6, Rho = 24, N = 1, Ph = 0.4f, S = 2.4f, Sy = 0.7f },
            new Source { Cx = -26, Cy = 10, Rho = 30, N = 1, Ph = 2.6f, S = 2f, Sy = 0.55f },
            new Source { Cx = 8, Cy = 22, Rho = 20, N = 2, Ph = 4.1f, S = 1.6f, Sy = 0.8f },
            new Source { Cx = -12, Cy = -26, Rho = 34, N = 1, Ph = 5.3f, S = 1.8f, Sy = 0.6f },
            new Source { Cx = 34, Cy = 18, Rho = 16, N = 2, Ph = 1.2f, S = 1.4f, Sy = 0.9f }
        };

        private readonly uint[] _C;
        private readonly int _n;
        private readonly float[] _r, _th, _ln, _nz;
        private float _t;

        public PxVoidOrb()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _n = (int)Math.Round(VR * 2);
            int N = _n * _n;
            _r = new float[N]; _th = new float[N]; _ln = new float[N]; _nz = new float[N];
            for (int j = 0; j < _n; j++)
                for (int i = 0; i < _n; i++)
                {
                    float x = i - VR + 0.5f, y = j - VR + 0.5f;
                    int k = j * _n + i;
                    float a = (float)Math.Atan2(y, x), d = (float)Math.Sqrt(x * x + y * y);
                    _r[k] = d;
                    _th[k] = a;
                    _ln[k] = (float)Math.Log(Math.Max(1f, d));
                    _nz[k] = PxMath.Fbm((float)Math.Cos(a) * 2.5f + _ln[k] * 2.4f,
                        (float)Math.Sin(a) * 2.5f + _ln[k] * 2.4f, 17, 3);
                }
        }

        private float Wind => (PxMath.TAU * 2f) / D;

        /// <summary>两圈吞咽：边缘一亮、旋涡一旺、一圈环被吞进去。</summary>
        private float Gulp(float t)
        {
            float s = 0f;
            foreach (float g in GULPS)
            {
                float q = PxMath.Fract(t / D - g + 0.5f) - 0.5f;
                s += (float)Math.Exp(-(q * D / 0.07f) * (q * D / 0.07f));
            }
            return s;
        }

        /// <summary>旋涡：三臂暗尘卷入，抖动面纱里穿细亮丝，沿臂竞内，迎光缘转白紫，近缘烧热。</summary>
        private void Vortex(PxPainter p, float t, float g)
        {
            float wf = (PxMath.TAU * 12f) / D;
            for (int j = 0; j < _n; j++)
                for (int i = 0; i < _n; i++)
                {
                    int k = j * _n + i;
                    float rr = _r[k];
                    if (rr < GAP || rr > VR) continue;
                    float env = PxMath.Smooth(VR, VR * 0.42f, rr) * PxMath.Smooth(GAP, GAP + 4f, rr);
                    float ph = ARMS * _th[k] + K * _ln[k] + Wind * t + _nz[k] * 2.6f;
                    float cs = (float)Math.Cos(ph);
                    float A = (0.5f + 0.5f * cs) * env * (1f + 0.4f * g);
                    if (A < 0.16f) continue;
                    float x = i - VR + 0.5f, y = Y + j - VR + 0.5f;
                    float hot = 1f - PxMath.Smooth(GAP, GAP + 16f, rr);
                    float fil = (float)Math.Cos(12f * _th[k] + 28f * _ln[k] + wf * t + _nz[k] * 1.6f);
                    // 流痕断成虚点，随流向内奔
                    float dash = (float)Math.Cos(9f * _ln[k] * 2.2f + 2.2f * _th[k] + wf * 0.75f * t);
                    if (fil > 0.86f && A > 0.3f && dash > -0.55f)
                    {
                        uint c = hot > 0.6f ? _C[7] : (hot > 0.25f || fil > 0.97f) && dash > 0f ? _C[6] : _C[5];
                        p.Px(x, y, c);
                        p.Light(x, y, c, 0.1f + 0.2f * hot);
                        continue;
                    }
                    // 臂的迎光缘：转进光里
                    if (A > 0.36f && A < 0.46f && (float)Math.Sin(ph) > 0f)
                    {
                        p.Px(x, y, hot > 0.4f ? _C[6] : _C[4]);
                        continue;
                    }
                    // 面纱：半透明暗尘，臂心处更密
                    p.Blend(x, y, A > 0.6f ? _C[3] : _C[2], Math.Min(0.75f, (A - 0.16f) * 1.4f));
                }
        }

        /// <summary>后方光线经过黑球的弯折：爱因斯坦环，远处光点经透镜拉成贴缘弧，对侧留一道淡像。</summary>
        private void Lensing(PxPainter p, float t, float g)
        {
            // 环本身淡，吞咽时转亮
            for (float a = 0f, st = 0.7f / E; a < PxMath.TAU; a += st)
            {
                float f = 0.5f + 0.5f * (float)Math.Cos(5f * a - Wind * t) + 0.5f * g;
                p.Px((float)Math.Cos(a) * E, Y + (float)Math.Sin(a) * E,
                    f > 0.85f ? _C[5] : f > 0.45f ? _C[4] : _C[3]);
            }
            foreach (var s in SOURCES)
            {
                float q = (PxMath.TAU * s.N * t) / D + s.Ph;
                float sx = s.Cx + s.Rho * (float)Math.Cos(q);
                float sy = s.Cy + s.Rho * (float)Math.Sin(q) * s.Sy;
                float b = Math.Max(0.3f, (float)Math.Sqrt(sx * sx + sy * sy));
                float al = (float)Math.Atan2(sy, sx);
                float root = (float)Math.Sqrt(b * b + 4f * E * E);
                var images = new (float R, float A0, float W)[]
                {
                    ((b + root) / 2f, al, 1f), ((root - b) / 2f, al + (float)Math.PI, 0.55f)
                };
                foreach (var im in images)
                {
                    if (im.R < R + 1.5f) continue;
                    float mag = (im.R / b) * im.W;
                    float hw = Math.Min((float)Math.PI, (s.S * 1.6f) / (2f * b));
                    float step = 0.6f / im.R;
                    for (float a = im.A0 - hw; a <= im.A0 + hw + 1e-6f; a += step)
                    {
                        float u = hw > 0f ? Math.Abs(a - im.A0) / hw : 0f;
                        float x = (float)Math.Cos(a) * im.R, y = Y + (float)Math.Sin(a) * im.R;
                        p.Dot(x, y, u < 0.3f && mag > 0.8f ? PxColor.White : u < 0.65f ? _C[7] : _C[5],
                            Math.Min(1f, mag * 1.4f) * (1.15f - u));
                        if (mag > 1.2f && u < 0.6f)
                            p.Dot(x + (float)Math.Cos(a), y + (float)Math.Sin(a), _C[6], 0.8f);
                    }
                    p.Glow((float)Math.Cos(im.A0) * im.R, Y + (float)Math.Sin(im.A0) * im.R,
                        4f + Math.Min(10f, hw * im.R), _C[6], Math.Min(0.5f, 0.18f * mag));
                }
            }
        }

        /// <summary>黑球：虚空黑，一点暗反光与内侧新月，一圈淡边沿缘游走。</summary>
        private void Orb(PxPainter p, float t, float g)
        {
            p.Shade(-R - 1f, Y - R - 1f, R + 1f, Y + R + 1f, (x, y, o) =>
            {
                float dx = x, dy = y - Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > R + 0.5f) return;
                float a = (float)Math.Atan2(dy, dx);
                if (d > R - 0.6f)
                {
                    float f = 0.5f * (float)Math.Cos(3f * a - Wind * t)
                        + 0.3f * (float)Math.Cos(7f * a + (PxMath.TAU * 3f * t) / D + 1f)
                        + 0.25f * (float)Math.Cos(13f * a - (PxMath.TAU * 5f * t) / D + 2f) + g;
                    o.C = f > 0.5f ? PxColor.White : f > 0.05f ? _C[6] : f > -0.4f ? _C[5] : _C[4];
                    return;
                }
                if (R - d < 1.4f && (float)Math.Cos(a - 0.8f) > 0.6f) { o.C = _C[2]; return; }
                if ((dx + R * 0.42f) * (dx + R * 0.42f) + (dy + R * 0.45f) * (dy + R * 0.45f) < 1.6f)
                { o.C = _C[3]; return; }
                o.C = _C[0];
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = _t % D;
            float g = Gulp(t);
            p.Glow(0, -1f, 52f, _C[4], 0.22f + 0.1f * g);
            Vortex(p, t, g);
            Lensing(p, t, g);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % D;
            float g = Gulp(t);
            // 从地面卷起、弯向黑球的尘
            PxShadowLib.Cycle(t, D, 14, SEED + 2, r => r.Range(1.6f, 2.4f), (age, L, r) =>
            {
                float x0 = r.Range(-44f, 44f);
                float u = (float)Math.Pow(age / L, 1.7f);
                float side = Math.Sign(x0) == 0 ? 1f : Math.Sign(x0);
                float ea = (float)Math.PI / 2f + side * r.Range(0.3f, 1f);
                float ex = (float)Math.Cos(ea) * R, ey = Y + (float)Math.Sin(ea) * R;
                float mx = x0 * 0.2f, my = -18f - r.Range(0f, 12f);
                float x = (1f - u) * (1f - u) * x0 + 2f * (1f - u) * u * mx + u * u * ex;
                float y = (1f - u) * (1f - u) * -1f + 2f * (1f - u) * u * my + u * u * ey;
                if (age < 0.5f) p.Disc(x0, -1.5f, 2f + age * 6f, _C[3], 0.4f * (1f - age / 0.5f));
                p.Dot(x, y, u > 0.6f ? _C[7] : u > 0.25f ? _C[6] : _C[5], Math.Min(1f, age * 4f));
                if (u > 0.3f) p.Glow(x, y, 3f, _C[5], 0.25f);
            });
            // 光尘沿臂旋入，越落越快，被吞到缘时一闪
            PxShadowLib.Cycle(t, D, 30, SEED, r => r.Range(1.1f, 1.8f), (age, L, r) =>
            {
                float th0 = r.Range(0f, PxMath.TAU);
                if ((float)Math.Sin(th0) > 0.75f) th0 = -th0;
                float r0 = r.Range(30f, 64f), sw = r.Range(1.4f, 2.6f);
                uint col = r.Pick(new[] { PxColor.White, _C[7], _C[6], _C[6], _C[5] });
                (float X, float Y, float RR) Pos(float aa)
                {
                    float u = PxMath.Clamp(aa / L);
                    float k = (float)Math.Pow(u, 1.8f);
                    float rr = R + 1f + (r0 - R - 1f) * (1f - k);
                    float th = th0 - sw * (k + 0.5f * u);
                    return ((float)Math.Cos(th) * rr, Y + (float)Math.Sin(th) * rr, rr);
                }
                var a = Pos(age);
                var b = Pos(age - 0.05f);
                float al = Math.Min(1f, age * 5f);
                if (a.RR < R + 3f)
                {
                    p.Px(a.X, a.Y, PxColor.White);
                    p.Glow(a.X, a.Y, 5f, _C[6], 0.5f);
                    return;
                }
                p.Line(b.X, b.Y, (b.X + a.X) / 2f, (b.Y + a.Y) / 2f, _C[4], al * 0.8f);
                p.Line((b.X + a.X) / 2f, (b.Y + a.Y) / 2f, a.X, a.Y, col, al);
                p.Glow(a.X, a.Y, 3f, col, 0.3f * al);
            });
            // 长虚点光痕从更外侧射入，头白（不从地下起）
            PxShadowLib.Cycle(t, D, 9, SEED + 1, r => 0.42f, (age, L, r) =>
            {
                float th = r.Range(0f, PxMath.TAU);
                if ((float)Math.Sin(th) > 0.45f) th = -th;
                float r0 = r.Range(56f, 74f);
                float u = age / L;
                float k = ((float)Math.Exp(3f * u) - 1f) / ((float)Math.Exp(3f) - 1f);
                float rr = r0 - (r0 - R - 1f) * k;
                float len = 2f + 10f * k;
                float ca = (float)Math.Cos(th), sa = (float)Math.Sin(th);
                for (float d = 0f; d <= len; d += 0.5f)
                    p.Dot(ca * (rr + d), Y + sa * (rr + d),
                        d < 1f ? PxColor.White : d < len * 0.5f ? _C[6] : _C[4],
                        d < len * 0.5f ? 1f : 1.2f - d / len);
                p.Glow(ca * rr, Y + sa * rr, 4f, _C[6], 0.4f);
            });
            // 吞咽后一圈淡环被吸入
            foreach (float gp in GULPS)
            {
                float u = PxMath.Wrap(t / D - gp, 0.4f / D);
                if (u >= 1f) continue;
                float rr = R + 2f + (VR - R) * (1f - PxMath.InQuad(u));
                PxShadowLib.RingFast(p, 0, Y, rr, 1f, _C[4], 0.35f * (1f - u));
                PxShadowLib.RingLight(p, 0, Y, rr, 4f, _C[5], 0.3f * (1f - u));
            }
            Orb(p, t, g);
            PxShadowLib.Halo(p, 0, Y, R - 0.5f, R + 7f, _C[6], 0.6f + 0.3f * g);
            PxShadowLib.Halo(p, 0, Y, R - 0.5f, R + 46f, _C[4], 0.38f + 0.15f * g);
            PxShadowLib.Unlight(p, -R, Y - R, R, Y + R, (x, y) => x * x + (y - Y) * (y - Y) < (R - 0.6f) * (R - 0.6f));
        }
    }
}
