using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 法术充能（上游 src/fx/arcane/spell-charge.js 的移植）：光粒与冲刺线螺旋汇入掌心，
    /// 多圈倾斜光环收束成脉动法球，电弧裂纹在球体外噼啪闪跳，待发待射。
    /// 120×86、原点 (44,80)、时长 1.6s 循环。
    /// 充能配方改编自 Sprite Fusion 开源能量充能（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 差异：上游依赖角色姿势（meta.actor=2），此为无 actor 版，不画角色掩膜。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSpellCharge : IPxEffect
    {
        public const int FrameW = 120;
        public const int FrameH = 86;
        public const int FrameOx = 44;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("spell-charge", "法术充能",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float HX = 15f;
        private const float HY = -22f;
        private const int RINGS = 4;
        private const float RT = 0.5f;
        private const int Seed = 5;

        private readonly uint[] _c;
        private readonly float[] _landings;
        private float _t;

        public PxSpellCharge() : this(null, Seed) { }

        public PxSpellCharge(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _landings = new float[RINGS];
            for (int k = 0; k < RINGS; k++) _landings[k] = k * D / RINGS + RT;
        }

        private float SinceLast(float t)
        {
            float m = float.MaxValue;
            foreach (float l in _landings)
            {
                float d = (((t - l) % D) + D) % D;
                if (d < m) m = d;
            }
            return m;
        }

        private void Orb(PxPainter p, uint[] C, float x, float y, float r, float ph)
        {
            // 环绕射线
            for (int i = 0; i < 8; i++)
            {
                float a = i / 8f * PxMath.TAU + ph * (PxMath.TAU / 8f) * 3f;
                float l = (1.5f + 4.5f * Math.Abs(PxArcaneLib.LoopNoise(ph, 3f, i * 7 + 1)))
                    * (i % 2 != 0 ? 0.7f : 1f);
                float x0 = x + (float)Math.Cos(a) * (r + 1.2f);
                float y0 = y + (float)Math.Sin(a) * (r + 1.2f);
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * l, y0 + (float)Math.Sin(a) * l,
                    u => u < 0.4f ? C[6] : i % 2 != 0 ? C[4] : C[5],
                    u => u < 0.6f ? 1f : 1.6f - u);
            }
            // 球：紫边、左上受光体、大白心
            p.Circle(x, y, r + 1.3f, C[4]);
            p.Circle(x, y, r + 0.3f, C[5]);
            p.Circle(x - r * 0.12f, y - r * 0.12f, r * 0.8f, C[6]);
            p.Circle(x, y, r * 0.5f, PxColor.White);

            // 从白心穿出到壳体的细丝电弧
            var R = new PxMath.Rng((int)PxMath.Hash((int)Math.Floor(_t * 15f), 77));
            for (int i = 0; i < 3; i++)
            {
                float a = R.Range(0f, PxMath.TAU);
                float a2 = a + R.Range(-0.6f, 0.6f);
                var pts = PxArc.Bolt(R,
                    x + (float)Math.Cos(a) * r * 0.4f, y + (float)Math.Sin(a) * r * 0.4f,
                    x + (float)Math.Cos(a2) * (r + 0.6f), y + (float)Math.Sin(a2) * (r + 0.6f),
                    0.45f, 3);
                for (int s = 1; s < pts.Count; s++)
                    p.Line(pts[s - 1][0], pts[s - 1][1], pts[s][0], pts[s][1],
                        u => u < 0.6f ? PxColor.White : C[6]);
            }
            p.Px(x - r * 0.5f, y - r * 0.62f, PxColor.White);
        }

        private void RingAt(PxPainter p, uint[] C, float x, float y, float rr, float sy, float rot, float q)
        {
            int n = (int)Math.Ceiling(rr * PxMath.TAU * 1.4f);
            float c = (float)Math.Cos(rot), s = (float)Math.Sin(rot);
            uint col = q > 0.85f ? PxColor.White : q > 0.55f ? C[6] : C[5];
            float a = Math.Min(1f, q * 3f);
            for (int j = 0; j < n; j++)
            {
                float g = j / (float)n * PxMath.TAU;
                float lx = (float)Math.Cos(g) * rr;
                float ly = (float)Math.Sin(g) * rr * sy;
                float px = x + lx * c - ly * s;
                float py = y + lx * s + ly * c;
                if (py > -0.5f) continue;
                p.Dot(px, py, col, a);
                if (j % 10 == 0) p.Glow(px, py, 5f, C[5], 0.12f * a);
            }
        }

        public void Update(float dt) { _t += dt; if (_t > D) _t -= D; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            float ph = _t / D;
            int S = Seed;
            int f = (int)Math.Floor(_t * 30f);

            float since = SinceLast(_t);
            float swell = (float)Math.Exp(-((since / 0.07f) * (since / 0.07f)))
                + 0.5f * (float)Math.Exp(-((since / 0.18f) * (since / 0.18f)));
            float r = 6.1f + 0.5f * (float)Math.Sin(ph * PxMath.TAU * 4f) + 1.4f * swell;
            float jit = swell > 0.4f ? (f % 2 != 0 ? 1f : -1f) : 0f;
            float x = HX + jit;
            float y = HY;

            // 螺旋汇入的冲刺线
            PxArcaneLib.Cycle(_t, D, 110, S * 3 + 1, g => g.Range(0.2f, 0.34f), (age, life, R, i) =>
            {
                float a0 = R.Range(2.8f, 5.75f);
                float d0 = R.Range(20f, 52f);
                float spin = R.Range(0.6f, 1.3f);
                (float Px, float Py) Pos(float q)
                {
                    float a = a0 + spin * q * q;
                    float d = d0 * (1f - q * q) + r;
                    return (HX + (float)Math.Cos(a) * d, HY + (float)Math.Sin(a) * d * 0.92f);
                }
                float q = age / life;
                var (px, py) = Pos(q);
                var (qx, qy) = Pos(Math.Min(1f, q + 0.02f));
                PxArcaneLib.Streak(p, px, py, (qx - px) / (0.02f * life), (qy - py) / (0.02f * life),
                    R.Chance(0.55f) ? C[6] : C[5],
                    Math.Min(1f, q * 4f) * (1f - PxMath.Smooth(0.9f, 1f, q)), 7f,
                    0.4f * (1f - PxMath.Smooth(0.6f, 0.9f, q)));
            });

            // 慢速漂移汇入的光粒
            PxArcaneLib.Cycle(_t, D, 56, S * 3 + 2, g => g.Range(0.4f, 0.7f), (age, life, R, i) =>
            {
                float a0 = R.Range(2.6f, 5.2f);
                float d0 = R.Range(12f, 32f);
                float spin = R.Range(1f, 2.2f);
                float size = R.Range(0.6f, 1f);
                (float Px, float Py) Pos(float q)
                {
                    float a = a0 + spin * q;
                    float d = d0 * (1f - PxMath.InQuad(q)) + r;
                    return (HX + (float)Math.Cos(a) * d, HY + (float)Math.Sin(a) * d);
                }
                float q = age / life;
                var (px, py) = Pos(q);
                var (qx, qy) = Pos(Math.Min(1f, q + 0.02f));
                uint col = R.Pick(new[] { C[5], C[6], C[6], PxColor.White });
                float ka = Math.Min(1f, q * 3f) * (q > 0.9f ? (1f - q) / 0.1f : 1f);
                PxArcaneLib.Mote(p, px, py, (qx - px) / (0.02f * life), (qy - py) / (0.02f * life),
                    col, size, ka, 0.3f * (1f - PxMath.Smooth(0.55f, 0.85f, q)));
            });

            // 收束的倾斜光环
            for (int k = 0; k < RINGS; k++)
            {
                foreach (float off in new[] { -D, 0f })
                {
                    float q = (_t - k * D / RINGS - off) / RT;
                    if (q < 0f || q >= 1f) continue;
                    float rr = r + 1.5f + 22f * (1f - PxMath.InQuad(q));
                    float[,] shape = { { 1f, 0f }, { 0.38f, 0.55f }, { 1f, 0f }, { 0.42f, -0.7f } };
                    RingAt(p, C, x, y, rr, shape[k, 0], shape[k, 1], q);
                }
            }

            Orb(p, C, x, y, r, ph);

            // 球体外噼啪闪跳的电弧
            int w = (int)Math.Floor(f / 2f);
            var Rw = new PxMath.Rng((int)PxMath.Hash(S, w, 3));
            int n = (Rw.Next() < 0.6f ? 1 : 0) + (swell > 0.3f ? 1 : 0);
            float fresh = f % 2 == 0 ? 0.8f : 0.4f;
            for (int i = 0; i < n; i++)
            {
                float a = Rw.Range(0f, PxMath.TAU);
                float L = Rw.Range(5f, 10f) * (1f + swell * 0.4f);
                float a1 = a + Rw.Range(-0.5f, 0.5f);
                float x0 = x + (float)Math.Cos(a) * (r + 0.5f);
                float y0 = y + (float)Math.Sin(a) * (r + 0.5f);
                float x1 = x0 + (float)Math.Cos(a1) * L;
                float y1 = Math.Min(-2f, y0 + (float)Math.Sin(a1) * L);
                var main = PxArc.Bolt(Rw, x0, y0, x1, y1, 0.35f, 5);
                PxArc.Draw(p, main, C[3], C[5], fresh);
                var forks = PxArc.Forks(Rw, main, Rw.Next() < 0.5f ? 1 : 0, L, 0.3f, 0.9f);
                foreach (var fork in forks) PxArc.Draw(p, fork, C[3], C[5], fresh);
            }

            // 环绕眨眼的光点
            PxArcaneLib.Cycle(_t, D, 7, S * 3 + 4, 0.22f, (age, life, R, i) =>
            {
                float a = R.Range(0f, PxMath.TAU);
                float d = R.Range(r + 5f, r + 15f);
                float k = (float)Math.Sin(age / life * (float)Math.PI);
                PxSim.Sparkle(p, x + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.9f,
                    1f + 2.5f * k, C[6], C[4], 0.4f * k);
            });
            if (since < 0.07f)
                PxSim.Sparkle(p, x, y, 4f + 6f * (1f - since / 0.07f), C[6], C[5], 0.5f);

            // 光：照亮施法者的宽池、热核、掌心下方
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 4f) + 0.2f * swell;
            p.Glow(x, y, 46f, C[4], 0.26f * pulse);
            p.GlowRing(x, y, r + 3f, 8f, C[5], 0.3f * pulse);
            p.Glow(x, y, r, C[6], 0.12f);
            p.Glow(HX, -1f, 22f, C[5], 0.16f * pulse);
        }
    }
}
