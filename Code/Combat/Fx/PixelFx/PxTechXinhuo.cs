using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火燃血·Heartfire（px-tech-xinhuo）：胸口居中一颗放大约 1.55 倍、由血红提亮到白热的心核，
    /// 随心跳 lub/dub 两拍鼓胀—收缩搏动，环光随两拍胀缩，重拍甩出一圈缓扩暖环，几点余烬上浮。
    /// 无立柱、无笼框、无电弧。112×100、原点 (56,88)、时长 2.4s、30fps；地面底。
    /// 自研单颗搏动心核（rage 两拍脉冲节奏参考，未搬其怒气纹/裂纹/蒸汽）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechXinhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinhuo", "心火燃血·Heartfire",
            112, 100, 56, 88, 2.4f, 30, "ground");

        private const float Duration = 2.4f;
        private const float CY = -30f;
        private const float R0 = 15.5f;

        // [拍点, 强度, 重拍=1/轻拍=0, 衰减常数]：lub 重拍快速鼓胀，dub 轻拍小幅回落；一轮心跳 1.2s，2.4s 两轮。
        private static readonly float[][] BEATS =
        {
            new[] { 0.10f, 1.00f, 1f, 0.13f }, new[] { 0.30f, 0.50f, 0f, 0.20f },
            new[] { 1.30f, 1.00f, 1f, 0.13f }, new[] { 1.50f, 0.50f, 0f, 0.20f },
        };

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly List<float[]> _rings = new List<float[]>();
        private float _t;

        public PxTechXinhuo() : this(null, 35) { }

        public PxTechXinhuo(uint[] palette = null, int seed = 7)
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

        private static float Env(float a, float decay)
        {
            return a < 0.025f ? a / 0.025f : (float)Math.Exp(-(a - 0.025f) / decay);
        }

        private void Pulse(float t, out float heavy, out float light, out float all)
        {
            heavy = 0f;
            light = 0f;
            foreach (var b in BEATS)
            {
                float m = b[1] * Env(PxMath.Wrap(t - b[0], Duration), b[3]);
                if (b[2] >= 0.5f) heavy = Math.Max(heavy, m);
                else light = Math.Max(light, m);
            }
            all = Math.Max(heavy, light);
        }

        private static float Since(float t, float at) => PxMath.Wrap(t - at, Duration);

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;

            foreach (var b in BEATS)
            {
                if (Math.Abs(Since(t, b[0])) >= dt) continue;
                bool heavyBeat = b[2] >= 0.5f;
                if (heavyBeat)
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
                else
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(18f, 44f);
                        _ps.Spawn(PxKind.Mote, (float)Math.Cos(a) * R0 * 0.8f, CY + (float)Math.Sin(a) * R0 * 0.8f,
                            (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 8f,
                            _r.Range(0.25f, 0.5f), _c[4], 0.6f);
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

        private void DrawCore(PxPainter p, float heavy, float light, float all, float R)
        {
            p.Shade(-R - 2f, CY - R - 2f, R + 2f, CY + R + 2f, (x, y, o) =>
            {
                float d = HeartDepth(x, y, R);
                if (d < 0f) return;
                float heat = d * d * 0.5f + all * 0.6f;
                int ci = heat > 0.85f ? 7 : heat > 0.68f ? 6 : heat > 0.52f ? 5
                    : heat > 0.36f ? 4 : heat > 0.22f ? 3 : heat > 0.12f ? 2 : 1;
                o.C = _c[ci];
                o.A = Math.Min(1f, 0.6f + 0.4f * d);
            });
            // 白热心尖与左上高光
            p.Circle(0f, CY + R * 0.12f, 1.8f + heavy * 1.6f, _c[7]);
            p.Px(-R * 0.35f, CY - R * 0.42f, _c[6]);
        }

        private void DrawRings(PxPainter p, float heavy, float light, float all)
        {
            // 随心跳两拍胀缩的基础暖环
            float baseR = R0 * 1.12f * (1f + 0.10f * heavy + 0.05f * light);
            p.Circle(0f, CY, baseR, _c[4], 0.16f * all);
            for (int i = 0; i < 22; i++)
            {
                float a = (i / 22f) * PxMath.TAU;
                p.Dot((float)Math.Cos(a) * baseR, CY + (float)Math.Sin(a) * baseR * 0.8f,
                    all > 0.5f ? _c[5] : _c[3], 0.55f * all);
            }

            foreach (var rg in _rings)
            {
                float q = rg[1] / 0.55f;
                if (q < 0f || q > 1f) continue;
                float r = R0 + 30f * PxMath.OutCubic(q);
                float k = 1f - q;
                int n = (int)Math.Ceiling(r * 6f);
                for (int i = 0; i < n; i++)
                {
                    float a = (i / (float)n) * PxMath.TAU;
                    p.Dot((float)Math.Cos(a) * r, CY + (float)Math.Sin(a) * r * 0.8f,
                        q < 0.3f ? _c[7] : _c[5], k * 0.8f);
                }
                p.Glow(0f, CY, r, _c[4], 0.25f * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            Pulse(_t, out float heavy, out float light, out float all);
            // 心核外围暖红辉光，随搏动提亮
            p.Glow(0f, CY, R0 * 1.5f, _c[3], 0.20f + 0.25f * all);
            p.Glow(0f, CY, R0 * 2.0f, _c[2], 0.10f + 0.14f * heavy);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Pulse(_t, out float heavy, out float light, out float all);
            float R = R0 * (1f + 0.16f * heavy + 0.07f * light);
            DrawRings(p, heavy, light, all);
            DrawCore(p, heavy, light, all, R);
            _ps.Draw(p, "front");
            p.Glow(0f, CY, R * 0.7f, PxColor.White, 0.25f + 0.35f * all);
        }
    }
}
