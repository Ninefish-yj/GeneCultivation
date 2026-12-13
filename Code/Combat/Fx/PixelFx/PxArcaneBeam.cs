using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 奥术光束（上游 src/fx/arcane/arcane-beam.js 的移植）：白核束身、缠绕股线、顺束脉冲，
    /// 手部源火光旋射线，末端爆焰喷射线、冲击波环与上抛火花，束身两侧洒落光粒。
    /// 264×100、原点 (26, 84)、时长 1.2s 循环。
    /// 差异：上游依赖角色姿势（meta.actor=2），此为实现无 actor 版（束身/源火/末端均独立成画）。
    /// 光束与闪电画法改编自 Sprite Fusion 开源能量束（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxArcaneBeam : IPxEffect
    {
        public const int FrameW = 264;
        public const int FrameH = 100;
        public const int FrameOx = 26;
        public const int FrameOy = 84;
        public const float Duration = 1.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("arcane-beam", "奥术光束",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float HX = 15f;
        private const float HY = -24f;
        private const float L = 168f;
        private const float W = 6f;
        private const int Seed = 10;

        private readonly uint[] _c;
        private readonly uint[] _lv;

        public PxArcaneBeam() : this(null, Seed) { }

        public PxArcaneBeam(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _lv = new[] { PxColor.White, _c[6], _c[5], _c[4], _c[3], _c[2] };
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            uint[] C = _c;
            float ph = t / D;
            int S = Seed;
            float EX = HX + L;

            // 束身：从白核向外抖动成紫边，行进中起伏、脉动
            for (float d = 0; d <= L; d += 0.5f)
            {
                float x = HX + d;
                float w = W * (1f + 0.12f * (float)Math.Sin(d * 0.35f - ph * PxMath.TAU * 8f))
                          * Math.Min(1f, (d + 3f) / 7f);
                float pulse = PxMath.Fract(d * 0.025f - ph * 4f) < 0.07f ? 1f : 0f;
                for (float q0 = -w * 1.3f; q0 <= w * 1.3f; q0 += 0.5f)
                {
                    float q = Math.Abs(q0) / w;
                    float y = HY + q0;
                    int lv = q < 0.2f ? 0 : q < 0.4f ? 1 : q < 0.62f ? 2 : q < 0.85f ? 3 : q < 1f ? 4 : 5;
                    lv = Math.Max(0, lv - (int)pulse);
                    if (lv == 5 && PxArcaneLib.BayerAt(x, y) > (1.3f - q) / 0.3f) continue;
                    p.Px(x, y, _lv[lv]);
                }
                // 三股缠绕：迎面亮、背后隐
                for (int s = 0; s < 3; s++)
                {
                    float a = d * 0.17f - ph * PxMath.TAU * 6f + s * PxMath.TAU / 3f;
                    float off = (float)Math.Sin(a) * w * 1.05f;
                    if ((float)Math.Cos(a) > -0.15f)
                        p.Dot(x, HY + off, (float)Math.Cos(a) > 0.55f ? PxColor.White : C[6]);
                }
                if (((int)Math.Round(d * 2f) & 11) == 0)
                    p.Glow(x, HY, w * 2.2f + 4f, C[5], 0.2f);
            }

            // 源火：手部闪烁火团 + 旋转射线
            float fr = 4.2f + (float)Math.Sin(ph * PxMath.TAU * 10f) * 0.6f;
            for (int i = 0; i < 4; i++)
            {
                float a = ph * PxMath.TAU * 2.5f + i * PxMath.TAU / 4f;
                float l = 7f + 3f * (float)Math.Sin(ph * PxMath.TAU * 6f + i);
                p.Line(HX, HY, HX + (float)Math.Cos(a) * l, HY + (float)Math.Sin(a) * l,
                    u => u < 0.5f ? PxColor.White : C[6],
                    u => u < 0.6f ? 1f : 1.6f - u);
            }
            p.Circle(HX, HY, fr + 1.5f, C[4]);
            p.Circle(HX, HY, fr, C[6]);
            p.Circle(HX, HY, fr * 0.6f, PxColor.White);
            p.Glow(HX, HY, 32f, C[5], 0.8f);
            // 能量被吸回手中
            PxArcaneLib.Cycle(t, D, 10, S * 3 + 1, 0.18f, (age, life, r, i) =>
            {
                float a = r.Range(0f, PxMath.TAU);
                float dd = 16f * (1f - age / life) + 3f;
                float x = HX + (float)Math.Cos(a) * dd;
                float y = HY + (float)Math.Sin(a) * dd;
                p.Dot(x, y, age / life > 0.6f ? PxColor.White : C[6]);
            });

            // 末端：热焰喷射线、冲击波环，火花上抛回溅后落下
            float ir = 5f + (float)Math.Sin(ph * PxMath.TAU * 12f) * 0.8f;
            for (int i = 0; i < 7; i++)
            {
                float a = (float)Math.PI + (i - 3) * 0.36f;
                float l = 8f + 8f * Math.Abs(PxArcaneLib.LoopNoise(ph, 4f, S * 7 + i));
                p.Line(EX, HY, EX + (float)Math.Cos(a) * l, HY + (float)Math.Sin(a) * l,
                    u => u < 0.4f ? PxColor.White : i % 2 != 0 ? C[5] : C[6],
                    u => u < 0.6f ? 1f : 1.6f - u);
            }
            for (int k = 0; k < 3; k++)
            {
                float q = PxMath.Fract(ph * 3f + k / 3f);
                PxArcaneLib.Ring(p, EX, HY, 3f + 15f * PxMath.OutCubic(q), Math.Max(1f, 2f * (1f - q)),
                    q < 0.25f ? PxColor.White : C[5], 1.1f - q);
            }
            p.Circle(EX, HY, ir + 1.5f, C[4]);
            p.Circle(EX, HY, ir, C[6]);
            p.Circle(EX, HY, ir * 0.55f, PxColor.White);
            p.Glow(EX, HY, 40f, C[5], 0.9f);
            p.Glow(EX, HY, 12f, PxColor.White, 0.6f);

            PxArcaneLib.Cycle(t, D, 220, S * 3 + 2, g => g.Range(0.18f, 0.5f), (age, life, r, i) =>
            {
                float a = (float)Math.PI * 1.5f + r.Range(-1.7f, 0.45f);
                float sp = r.Range(70f, 260f);
                float vx = (float)Math.Cos(a) * sp;
                float vy = (float)Math.Sin(a) * sp - 30f;
                PxArcaneLib.Fly(EX, HY, vx, vy, age, 480f, 2.2f, out float x, out float y);
                PxArcaneLib.FlyV(vx, vy, age, 480f, 2.2f, out float ux, out float uy);
                float k = 1f - age / life;
                if (y > -1f) return;
                uint head = k > 0.6f ? PxColor.White : k > 0.3f ? C[6] : C[5];
                float sp2 = (float)Math.Sqrt(ux * ux + uy * uy);
                if (sp2 <= 0.0001f) sp2 = 1f;
                float len = Math.Min(8f, 1f + sp2 * 0.022f);
                p.Line(x - ux / sp2 * len, y - uy / sp2 * len, x, y, u => u > 0.5f ? head : C[4]);
                p.Glow(x, y, 3f, head, 0.45f * k);
            });

            PxArcaneLib.Cycle(t, D, 6, S * 3 + 3, 0.3f, (age, life, r, i) =>
            {
                float k = (float)Math.Sin(age / life * (float)Math.PI);
                PxSim.Sparkle(p, EX + r.Range(-12f, 4f), HY + r.Range(-12f, 12f),
                    1f + 2.5f * k, C[6], C[5], 0.4f * k);
            });

            // 末端升起的紫色雾气
            PxArcaneLib.Cycle(t, D, 7, S * 3 + 5, g => g.Range(0.8f, 1.2f), (age, life, r, i) =>
            {
                float q = age / life;
                float x = EX + r.Range(-8f, 4f) - q * 6f;
                float y = HY - 4f - q * r.Range(14f, 24f);
                float rad = r.Range(3f, 5f) * (0.7f + 0.8f * q);
                p.Disc(x, y, rad, C[4], dd => 0.28f * (float)Math.Sin(q * (float)Math.PI) * (1f - dd * dd));
            });

            // 束身两侧洒落的光粒
            PxArcaneLib.Cycle(t, D, 16, S * 3 + 4, g => g.Range(0.3f, 0.6f), (age, life, r, i) =>
            {
                float q = age / life;
                float x = HX + r.Range(10f, L - 10f) + q * 20f;
                float y = HY + r.Sign() * (W + 1f + q * r.Range(4f, 10f));
                PxArcaneLib.Mote(p, x, y, 40f, (y - HY) * 1.5f,
                    r.Chance(0.5f) ? C[6] : C[5], 0.6f, 1f - q, 0.3f);
            });

            // 地面接住光
            p.Glow(EX, -1f, 30f, C[5], 0.25f);
            p.Glow(HX + L / 2f, -1f, 60f, C[4], 0.12f);
        }

        private float _t;
    }
}
