using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火燃血·Heartfire（px-tech-xinhuo）：胸口居中一颗血红心核，随心跳两拍鼓胀—收缩搏动，
    /// 重拍甩出一圈缓扩暖环，几点余烬上浮。无立柱、无笼框、无电弧。112×100、原点 (56, 88)、
    /// 时长 2.4s、30fps；地面底。自研单颗搏动心核（rage 两拍脉冲节奏参考，未搬其怒气纹/裂纹/蒸汽）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechXinhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinhuo", "心火燃血·Heartfire",
            112, 100, 56, 88, 2.4f, 30, "ground");

        private const float Duration = 2.4f;
        private const float CY = -30f;
        private const float R0 = 10f;

        // [拍点, 强度, 是否重拍]：lub 重拍 + dub 轻拍，一轮心跳在 1.2s 内，2.4s 两轮。
        private static readonly float[][] BEATS =
        {
            new[] { 0.10f, 1f, 1f }, new[] { 0.30f, 0.55f, 0f },
            new[] { 1.30f, 1f, 1f }, new[] { 1.50f, 0.55f, 0f },
        };

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly List<float[]> _rings = new List<float[]>();
        private float _t;

        public PxTechXinhuo() : this(null, 35) { }

        public PxTechXinhuo(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#260A08"), PxColor.Hex("#6E1610"), PxColor.Hex("#B83218"), PxColor.Hex("#E85526"),
                PxColor.Hex("#FF8A4A"), PxColor.Hex("#FFC8A0"), PxColor.Hex("#FFF4EA"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
        }

        private static float Env(float a)
        {
            return a < 0.03f ? a / 0.03f : (float)Math.Exp(-(a - 0.03f) / 0.12f);
        }

        private float PulseAt(float t)
        {
            float m = 0f;
            foreach (var b in BEATS)
                m = Math.Max(m, b[1] * Env(PxMath.Wrap(t - b[0], Duration)));
            return m;
        }

        private static float Since(float t, float at) => PxMath.Wrap(t - at, Duration);

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;

            foreach (var b in BEATS)
            {
                if (b[2] <= 0.5f) continue;
                if (Math.Abs(Since(t, b[0])) < dt)
                {
                    _rings.Add(new[] { b[0], 0f });
                    for (int i = 0; i < 8; i++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 80f);
                        _ps.Spawn(PxKind.Mote, (float)Math.Cos(a) * R0, CY + (float)Math.Sin(a) * R0,
                            (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 10f,
                            _r.Range(0.3f, 0.6f), _c[5], 0.7f);
                    }
                }
            }

            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                float age = Since(t, _rings[i][0]);
                _rings[i][1] = age;
                if (age > 0.55f) _rings.RemoveAt(i);
            }

            _ps.Update(dt);
        }

        /// <summary>心核轮廓：上两颗圆瓣，下收成尖；返回轮廓内的归一化深度 d（0 尖心、1 外缘），在外返回 -1。</summary>
        private static float HeartDepth(float x, float y, float R)
        {
            float u = x / R, v = (y - CY) / R;
            float lobL = (u + 0.38f) * (u + 0.38f) + (v + 0.30f) * (v + 0.30f);
            float lobR = (u - 0.38f) * (u - 0.38f) + (v + 0.30f) * (v + 0.30f);
            if (lobL < 0.55f * 0.55f || lobR < 0.55f * 0.55f)
                return 1f - (float)Math.Min(Math.Sqrt(lobL), Math.Sqrt(lobR)) / 0.55f;
            if (v >= -0.10f && v <= 0.92f)
            {
                float half = 0.62f * (1f - (v + 0.10f) / 1.02f);
                if (Math.Abs(u) <= half) return 1f - Math.Abs(u) / Math.Max(0.05f, half);
            }
            return -1f;
        }

        private void DrawCore(PxPainter p, float pulse, float R)
        {
            p.Shade(-R - 2f, CY - R - 2f, R + 2f, CY + R + 2f, (x, y, o) =>
            {
                float d = HeartDepth(x, y, R);
                if (d < 0f) return;
                float heat = d * d * 0.6f + pulse * 0.5f;
                int ci = heat > 0.85f ? 7 : heat > 0.68f ? 6 : heat > 0.5f ? 5
                    : heat > 0.34f ? 4 : heat > 0.2f ? 3 : heat > 0.1f ? 2 : 1;
                o.C = _c[ci];
                o.A = Math.Min(1f, 0.55f + 0.45f * d);
            });
            // 白热心尖与左上高光
            p.Circle(0f, CY + R * 0.12f, 1.6f + pulse * 1.4f, _c[7]);
            p.Px(-R * 0.35f, CY - R * 0.42f, _c[6]);
        }

        private void DrawRings(PxPainter p)
        {
            foreach (var rg in _rings)
            {
                float q = rg[1] / 0.55f;
                if (q < 0f || q > 1f) continue;
                float r = R0 + 30f * PxMath.OutCubic(q);
                float k = 1f - q;
                for (int i = 0; i < (int)Math.Ceiling(r * 6f); i++)
                {
                    float a = (i / (float)(int)Math.Ceiling(r * 6f)) * PxMath.TAU;
                    p.Dot((float)Math.Cos(a) * r, CY + (float)Math.Sin(a) * r * 0.8f,
                        q < 0.3f ? _c[7] : _c[5], k * 0.8f);
                }
                p.Glow(0f, CY, r, _c[4], 0.25f * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float pulse = PulseAt(_t);
            p.Glow(0f, CY, 30f, _c[3], 0.18f + 0.25f * pulse);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float pulse = PulseAt(_t);
            float R = R0 * (1f + 0.16f * pulse);
            DrawRings(p);
            DrawCore(p, pulse, R);
            _ps.Draw(p, "front");
            p.Glow(0f, CY, 10f, PxColor.White, 0.3f + 0.4f * pulse);
        }
    }
}
