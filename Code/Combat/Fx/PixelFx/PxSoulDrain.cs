using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 噬魂漏斗（上游 shadow/soul-drain）：苍白魂魄在右侧被撕脱，沿一束流线拖进黑晶器皿，
    /// 每落一枚器皿紫焰一旺。208×120、原点 (40,110)、时长 3.2s 循环、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSoulDrain : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("soul-drain", "噬魂漏斗", 208, 120, 40, 110, 3.2f, 30, "ground");

        private const float VY = -50f, D = 3.2f, TRAVEL = 1.45f;
        private const int LINES = 11, SOULS = 4;
        private const int SEED = 8;

        private sealed class Stream
        {
            public float SX, SY, C1X, C1Y, C2X, C2Y;
        }

        private sealed class SoulQ { public float Born; public int Line; }

        private readonly uint[] _C;
        private readonly uint[] _S;
        private readonly Stream[] _ln;
        private readonly SoulQ[] _souls;

        private float _t;

        public PxSoulDrain()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _S = PxColor.Fit(PxShadowLib.Ramp(new[]
            {
                "#2c3f66", "#7d9fd0", "#cfe6ff", "#ffffff"
            }), 4);
            _ln = new Stream[LINES];
            for (int i = 0; i < LINES; i++)
            {
                float sx = 96f + PxMath.Rand(i, 1) * 64f;
                float sy = -88f + PxMath.Rand(i, 2) * 72f;
                float bend = (PxMath.Rand(i, 3) - 0.5f) * 50f;
                _ln[i] = new Stream
                {
                    SX = sx, SY = sy,
                    C1X = sx * 0.55f, C1Y = sy + bend,
                    C2X = 22f + PxMath.Rand(i, 4) * 14f, C2Y = VY + (sy - VY) * 0.25f
                };
            }
            _souls = new SoulQ[SOULS];
            for (int j = 0; j < SOULS; j++)
                _souls[j] = new SoulQ
                {
                    Born = (j + 0.15f + PxMath.Rand(j, 7) * 0.5f) * (D / SOULS),
                    Line = (int)Math.Floor(PxMath.Rand(j, 8) * LINES)
                };
        }

        /// <summary>流线 i 上 u 处（0 起点、1 器皿）的三次贝塞尔点。</summary>
        private static (float X, float Y) Along(Stream L, float u)
        {
            float v = 1f - u, a = v * v * v, b = 3f * v * v * u, c = 3f * v * u * u, d = u * u * u;
            float x = a * L.SX + b * L.C1X + c * L.C2X;
            float y = a * L.SY + b * L.C1Y + c * L.C2Y + d * (VY - L.SY) + d * L.SY;
            return (x, y);
        }

        /// <summary>近几圈落魂的总亮度（0..1.4）。</summary>
        private float Landings(float t)
        {
            float f = 0f;
            for (int j = 0; j < SOULS; j++)
            {
                float since = PxMath.Wrap(t - _souls[j].Born - TRAVEL, D);
                if (since < 1f) f += (float)Math.Exp(-since / 0.14f);
            }
            return Math.Min(1.4f, f);
        }

        /// <summary>黑晶器皿：两面晶棱由内部打紫光，硬棱线，一颗偷来的光心。</summary>
        private float Vessel(PxPainter p, float t, float f)
        {
            float y0 = VY + (float)Math.Sin((PxMath.TAU * t) / D) * 1.5f;
            const float W = 9f, UP = 14f, DN = 12f;
            p.Shade(-W - 1f, y0 - UP - 1f, W + 1f, y0 + DN + 1f, (x, y, o) =>
            {
                float dy = y - y0;
                float half = dy < 0f ? W * (1f + dy / UP) : W * (1f - dy / DN);
                if (half <= 0f || Math.Abs(x) > half + 0.6f) return;
                if (Math.Abs(x) > half - 0.4f) { o.C = f > 0.5f ? _C[6] : _C[1]; return; }
                bool ridge = Math.Abs(x + dy * 0.12f) < 0.6f;
                bool heart = Math.Abs(x) + Math.Abs(dy - 1f) < 2.6f + f * 1.5f;
                if (heart) { o.C = f > 0.4f ? PxColor.White : _C[6]; return; }
                if (ridge) { o.C = f > 0.3f ? _C[7] : _C[5]; return; }
                if (x < 0f) o.C = dy < 0f ? (f > 0.2f ? _C[5] : _C[4]) : _C[3];
                else o.C = dy < 0f ? _C[2] : _C[1];
            });
            p.Glow(0, y0, 30f + 14f * f, _C[5], 0.5f + 0.5f * f);
            p.Glow(0, y0 + 1f, 8f, PxColor.White, 0.25f + 0.6f * f);
            return y0;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = _t % D;
            // 漏斗：流线收进器皿，虚点沿线奔内，越近越亮
            for (int i = 0; i < LINES; i++)
            {
                var L = _ln[i];
                float ph = PxMath.Wrap(t + i * 0.37f, D) / D;
                float? px = null, py = null;
                for (float u = 0f; u <= 1.0001f; u += 0.01f)
                {
                    var (x, y) = Along(L, u);
                    float dash = (((u * 5f - ph * 10f + i * 0.3f) % 1f) + 1f) % 1f;
                    if (px != null)
                        p.Line(px.Value, py.Value, x, y, u > 0.6f ? _C[3] : _C[2], 0.4f + 0.6f * u);
                    if (dash < 0.18f)
                        p.Px(x, y, u > 0.7f ? _C[7] : u > 0.35f ? _C[6] : _C[5]);
                    px = x; py = y;
                }
            }
            p.Glow(10, VY, 40f, _C[4], 0.22f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % D;
            float f = Landings(t);
            // 魂魄被撕脱处：右侧一团淡雾
            PxShadowLib.Cycle(t, D, 10, SEED, r => r.Range(0.8f, 1.3f), (age, Lf, r) =>
            {
                float x = r.Range(100f, 150f), y = r.Range(-80f, -20f) - age * 18f, u = age / Lf;
                p.Dot(x, y, _S[2], (1f - u) * 0.8f);
                p.Glow(x, y, 4f, _S[1], 0.2f * (1f - u));
            });
            // 流线竞下的光痕，近器皿处加速，头白
            PxShadowLib.Cycle(t, D, 22, SEED + 1, r => r.Range(0.4f, 0.7f), (age, Lf, r) =>
            {
                var L = _ln[(int)Math.Floor(r.Next() * LINES)];
                float u0 = r.Range(0.15f, 0.5f);
                float q = u0 + (1f - u0) * (float)Math.Pow(age / Lf, 2.2f);
                float q2 = u0 + (1f - u0) * (float)Math.Pow(Math.Max(0f, age - 0.06f) / Lf, 2.2f);
                var (x, y) = Along(L, q);
                var (tx, ty) = Along(L, q2);
                p.Line(tx, ty, x, y, v => v > 0.7f ? PxColor.White : v > 0.35f ? _C[6] : _C[4]);
                p.Glow(x, y, 4f, _C[6], 0.35f);
            });
            float y0 = Vessel(p, t, f);
            // 绕器皿盘旋的光尘，前侧后侧交替
            for (int k = 0; k < 6; k++)
            {
                float a = (PxMath.TAU * 2f * t) / D + (k * PxMath.TAU) / 6f;
                float ex = (float)Math.Cos(a) * 15f, ey = (float)Math.Sin(a) * 5f - 2f, z = (float)Math.Sin(a);
                p.Px(ex, y0 + ey, z > 0f ? _C[7] : _C[4]);
                if (z > 0f) p.Glow(ex, y0 + ey, 4f, _C[6], 0.35f);
            }
            // 魂魄：淡头、空眼与开口，尾是一条晃动的丝，越被拖越快
            for (int j = 0; j < SOULS; j++)
            {
                var s = _souls[j];
                float age = PxMath.Wrap(t - s.Born, D);
                if (age > TRAVEL) continue;
                var L = _ln[s.Line];
                float u = (float)Math.Pow(age / TRAVEL, 1.8f);
                var (x, y) = Along(L, u);
                if (age < 0.18f)
                {
                    float k = 1f - age / 0.18f;
                    PxShadowLib.RingFast(p, L.SX, L.SY, 3f + 9f * (1f - k), 1f, k > 0.5f ? _S[2] : _S[1]);
                    p.Glow(L.SX, L.SY, 12f, _S[1], 0.5f * k);
                }
                // 尾：头近处淡，收薄成紫
                for (int k = 14; k >= 1; k--)
                {
                    float uu = (float)Math.Pow(Math.Max(0f, age - k * 0.03f) / TRAVEL, 1.8f);
                    var (tx, ty) = Along(L, uu);
                    float w = (float)Math.Sin(t * 12f + k * 0.8f + j) * k * 0.16f;
                    float r = Math.Max(0.5f, 2.6f - k * 0.17f);
                    p.Disc(tx, ty + w, r, k < 4 ? _S[2] : k < 9 ? _S[1] : _C[5], 0.75f * (1f - k / 15f));
                }
                // 头：淡圆脸、空眼开口，近器皿时被拉长
                float near = PxMath.Smooth(0.82f, 1f, u);
                float hr = 3.4f - near * 1.6f;
                p.Circle(x, y, hr + 0.8f, _S[1]);
                p.Circle(x, y, hr, _S[2]);
                p.Px(x - 1f, y - 2f, _S[3]);
                p.Px(x - 2f, y - 1f, _S[3]);
                if (near < 0.5f)
                {
                    p.Px(x - 1.5f, y, _S[0]);
                    p.Px(x + 1.5f, y, _S[0]);
                    p.Px(x, y + 1.6f, _S[0]);
                    p.Px(x, y + 2.4f, _S[0]);
                }
                p.Glow(x, y, 10f, _S[1], 0.5f);
            }
            // 每落一枚：心口一亮，晶器荡开一圈
            for (int j = 0; j < SOULS; j++)
            {
                float since = PxMath.Wrap(t - _souls[j].Born - TRAVEL, D);
                if (since < 0.3f)
                {
                    float k = since / 0.3f;
                    PxShadowLib.RingFast(p, 0, y0, 6f + 18f * PxMath.OutCubic(k), Math.Max(1f, 2f * (1f - k)),
                        k < 0.4f ? _C[7] : k < 0.7f ? _C[5] : _C[3]);
                }
            }
            PxShadowLib.Halo(p, 0, y0, 4f, 22f, _C[6], 0.25f * f);
        }
    }
}
