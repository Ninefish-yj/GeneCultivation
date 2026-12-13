using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 重打细丝、玻璃壳与高光弧、核心改编自 Sprite Fusion 开源能量球
    // (https://www.spritefusion.com/pixel-art-vfx/energy)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>一条伸向玻璃壳的等离子触须。</summary>
    internal struct PlasmaTendril
    {
        public float A;
        public bool Front;
        public float Ex, Ey, W1, W2;
        public bool Rim;
    }

    /// <summary>
    /// 等离子球（上游 plasma-ball）：暗座上一颗玻璃球，游走的等离子丝从核心伸到玻璃、触到壳处扇出亮脚，
    /// 照亮底座与地面。3s 循环，112×104，原点 (56,96)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPlasmaBall : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "plasma-ball", "等离子球", 112, 104, 56, 96, 3f, 30, "ground");

        private const int FPS = 30;
        private const int N = 90;
        private const float GX = 0f;
        private const float GY = -55f;
        private const float RG = 24f;

        private static readonly uint[] Base =
        {
            PxColor.Hex("#0d0b12"), PxColor.Hex("#17131f"), PxColor.Hex("#231d2d"),
            PxColor.Hex("#342b43"), PxColor.Hex("#4b3f60"), PxColor.Hex("#6b5c87")
        };

        private readonly uint[] _c;
        private readonly int _tendrils;
        private readonly int _seed;
        private float _t;

        public PxPlasmaBall(uint[] palette = null, int tendrils = 9, int seed = 6)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a0828"), PxColor.Hex("#3b0f5e"), PxColor.Hex("#6a1d9c"), PxColor.Hex("#a03ad6"),
                PxColor.Hex("#d46cf2"), PxColor.Hex("#f2a8ff"), PxColor.Hex("#ffe2ff"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 8);
            _tendrils = tendrils;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private static float LoopNoise(float phase, float radius, int seed)
        {
            float a = phase * PxMath.TAU;
            return PxMath.Noise2((float)Math.Cos(a) * radius + 50f, (float)Math.Sin(a) * radius + 50f, seed);
        }

        private PlasmaTendril Tendril(int i, int n, float ph)
        {
            float a = ((i + 0.5f) / n) * PxMath.TAU + 0.9f * LoopNoise(ph, 0.9f, _seed + i * 7);
            float z = LoopNoise(ph, 0.7f, _seed + i * 7 + 3);
            float rho = RG * (0.72f + 0.28f * (float)Math.Sqrt(1f - Math.Min(1f, z * z * 1.6f)));
            return new PlasmaTendril
            {
                A = a,
                Front = z > -0.15f,
                Ex = GX + (float)Math.Cos(a) * rho,
                Ey = GY + (float)Math.Sin(a) * rho,
                Rim = rho > RG * 0.93f,
                W1 = LoopNoise(ph, 1.1f, _seed + i * 7 + 5),
                W2 = LoopNoise(ph, 1.3f, _seed + i * 7 + 6)
            };
        }

        /// <summary>底座：一只被球从上方照亮的喇叭座，玻璃下的一圈颈。</summary>
        private void Pedestal(PxPainter p, float glow)
        {
            p.Shade(-18f, -32f, 18f, 0f, (x, y, o) =>
            {
                float hw = y < -27f ? 7f : y < -2f ? 9f + ((y + 27f) / 25f) * 6f : 16f;
                if (Math.Abs(x) > hw) return;
                float u = (x / hw + 1f) / 2f;
                if (y < -27f)
                {
                    o.C = y < -30f ? (u < 0.6f ? _c[4] : Base[5]) : u < 0.3f ? Base[5] : u < 0.75f ? Base[3] : Base[1];
                }
                else if (y >= -2f)
                {
                    o.C = y < -1f ? (u < 0.55f ? Base[4] : Base[2]) : Base[1];
                }
                else
                {
                    int i = u < 0.1f ? 2 : u < 0.2f ? 3 : u < 0.3f ? 5 : u < 0.42f ? 4
                        : u < 0.6f ? 3 : u < 0.8f ? 2 : u < 0.92f ? 1 : 0;
                    o.C = y < -24f && u < 0.5f
                        ? PxColor.Mix(Base[i], _c[4], 0.3f * glow)
                        : y > -5f ? Base[Math.Max(0, i - 1)] : Base[i];
                }
            });
            p.Px(9f, -9f, _c[5]);
            p.Glow(9f, -9f, 3f, _c[5], 0.5f);
        }

        private void DrawTendril(PxPainter p, PlasmaTendril q, int i, bool bright)
        {
            float sx = GX + (float)Math.Cos(q.A) * 4.5f;
            float sy = GY + (float)Math.Sin(q.A) * 4.5f;
            float dx = q.Ex - sx, dy = q.Ey - sy;
            float L = Math.Max(1e-6f, (float)Math.Sqrt(dx * dx + dy * dy));
            float nx = -dy / L, ny = dx / L;
            var r = PxLightningLib.RngOf(_seed, 17, i, _frame);

            var pts = new List<float[]>();
            int m = Math.Max(4, (int)Math.Round(L / 2.2f));
            for (int j = 0; j <= m; j++)
            {
                float u = j / (float)m;
                float w = 3.2f * q.W1 * (float)Math.Sin(Math.PI * u)
                    + 1.6f * q.W2 * (float)Math.Sin(PxMath.TAU * u + i);
                float jit = (j != 0 && j < m) ? r.Range(-0.7f, 0.7f) : 0f;
                pts.Add(new[]
                {
                    sx + dx * u + nx * (w + jit),
                    sy + dy * u + ny * (w + jit)
                });
            }

            var paths = new List<PxBoltPath> { new PxBoltPath { Pts = pts, W = 1f } };
            for (int k = 0; k < 3; k++)
            {
                float bx = pts[m - 2][0], by = pts[m - 2][1];
                float a = q.A + (k - 1) * r.Range(0.25f, 0.45f);
                float l = r.Range(2.5f, 5f);
                paths.Add(new PxBoltPath
                {
                    W = 0.5f,
                    Pts = new List<float[]>
                    {
                        new[] { bx, by },
                        new[] { bx + (float)Math.Cos(a) * l * 0.5f + r.Range(-0.6f, 0.6f),
                                by + (float)Math.Sin(a) * l * 0.5f + r.Range(-0.6f, 0.6f) },
                        new[] { bx + (float)Math.Cos(a) * l, by + (float)Math.Sin(a) * l }
                    }
                });
            }

            bool hot = r.Next() < 0.2f;
            foreach (var q2 in paths)
            {
                for (int j = 0; j < q2.Pts.Count - 1; j++)
                {
                    float ax = q2.Pts[j][0], ay = q2.Pts[j][1];
                    float bx = q2.Pts[j + 1][0], by = q2.Pts[j + 1][1];
                    float u = j / (float)(q2.Pts.Count - 1);
                    if (bright && q2.W >= 1f) p.Line(ax + 1f, ay + 1f, bx + 1f, by + 1f, _c[3]);
                    uint c = !bright
                        ? (q2.W >= 1f ? _c[3] : _c[2])
                        : q2.W < 1f ? _c[6] : hot || u > 0.75f ? _c[6] : u < 0.2f ? _c[6] : _c[5];
                    p.Line(ax, ay, bx, by, c);
                    if (q2.W >= 1f && j % 3 == 0)
                        p.Glow(ax, ay, bright ? 6f : 4f, _c[4], bright ? (hot ? 0.4f : 0.24f) : 0.12f);
                }
            }

            if (bright)
            {
                p.Circle(q.Ex, q.Ey, 1.6f, _c[6]);
                p.Px(q.Ex, q.Ey, PxColor.White);
                p.Glow(q.Ex, q.Ey, 9f, _c[5], 0.55f);
                if (q.Rim)
                    for (int s = -1; s <= 1; s += 2)
                        p.Px(GX + (float)Math.Cos(q.A + s * 0.09f) * (RG - 0.5f),
                            GY + (float)Math.Sin(q.A + s * 0.09f) * (RG - 0.5f), _c[6]);
            }
            else p.Glow(q.Ex, q.Ey, 6f, _c[4], 0.25f);
        }

        private int _frame;

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            _frame = (int)Math.Floor(_t * FPS + 1e-6f) % N;
            float ph = _frame / (float)N;
            int n = _tendrils;
            var R = PxLightningLib.RngOf(_seed, 3, _frame);
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 6f) + 0.1f * (R.Next() - 0.5f);

            var ts = new List<PlasmaTendril>(n);
            for (int i = 0; i < n; i++) ts.Add(Tendril(i, n, ph));

            // 照亮地面与底座，再画底座
            p.Glow(0f, -6f, 52f, _c[3], 0.22f * pulse);
            Pedestal(p, pulse);

            // 玻璃：背后一层淡色，里面是等离子的辉光
            p.Shade(GX - RG, GY - RG, GX + RG, GY + RG, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x - GX) * (x - GX) + (y - GY) * (y - GY));
                if (d < RG - 0.5f)
                    p.Blend(x, y, d > RG - 4f ? _c[1] : _c[0], 0.22f + 0.4f * (float)Math.Pow(d / RG, 4));
            });
            p.Glow(GX, GY, RG + 14f, _c[3], 0.32f * pulse);
            p.GlowRing(GX, GY, RG - 1f, 5f, _c[3], 0.22f * pulse);

            for (int i = 0; i < ts.Count; i++) if (!ts[i].Front) DrawTendril(p, ts[i], i, false);

            // 核心：一颗电极球，脉动
            float cr = 3.6f + 0.5f * pulse;
            p.Circle(GX, GY, cr + 1.3f, _c[3]);
            p.Circle(GX, GY, cr, _c[5]);
            p.Circle(GX - 0.6f, GY - 0.6f, cr * 0.55f, _c[6]);
            p.Circle(GX - 0.8f, GY - 0.8f, cr * 0.25f, PxColor.White);
            p.Glow(GX, GY, 16f, _c[5], 0.65f * pulse);

            for (int i = 0; i < ts.Count; i++) if (ts[i].Front) DrawTendril(p, ts[i], i, true);

            // 玻璃壳：细边、左上亮高光弧、右下淡反光
            PxLightningLib.Ring(p, GX, GY, RG + 1.6f, 1f, (v, a) => _c[1]);
            PxLightningLib.Ring(p, GX, GY, RG + 0.6f, 1.1f, (v, a) =>
                a > 2.2f && a < 3.3f ? _c[5] : a > 0.3f && a < 1.3f ? _c[4] : _c[3]);
            PxLightningLib.Arc(p, GX, GY, RG - 1.6f, 1.3f, 3.55f, 4.55f,
                u => u > 0.25f && u < 0.7f ? PxColor.White : _c[6]);
            for (float a = 0.35f; a < 1.15f; a += 0.045f)
                p.Dot(GX + (float)Math.Cos(a) * (RG - 2.6f), GY + (float)Math.Sin(a) * (RG - 2.6f), _c[4], 0.85f);
            p.Px(GX - RG * 0.42f, GY - RG * 0.62f, PxColor.White);
        }
    }
}
