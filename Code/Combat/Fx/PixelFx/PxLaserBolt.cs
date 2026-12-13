using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 激光束（上游 projectiles/laser-bolt）：一发红色激光——圆头里白热芯，红环向后收窄成一线，
    /// 脉冲沿束身向后跑，尾端 shimmer 散成摇曳的虚划。128×32、原点 (108,16)、时长 0.5s 循环、夜空背景。
    /// 环带束身、行进脉冲与螺旋火星改编自 Sprite Fusion 的开源能量光束
    /// （https://www.spritefusion.com/pixel-art-vfx/energy），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLaserBolt : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("laser-bolt", "激光束",
            128, 32, 108, 16, 0.5f, 30, "sky");

        private readonly uint[] _c;
        private readonly float _length = 40f;
        private readonly int _seed = 2;
        private float _t;

        public PxLaserBolt()
        {
            _c = PxColor.Fit(new[]
            {
                PxColor.Hex("#2a0610"), PxColor.Hex("#5c0d1c"), PxColor.Hex("#9a1428"), PxColor.Hex("#d8243a"),
                PxColor.Hex("#ff4d5e"), PxColor.Hex("#ff8a94"), PxColor.Hex("#ffd0d4"), PxColor.White
            }, 8);
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float L = _length, D = Meta.Duration;
            int S = _seed;
            float ph = t / D;
            int fr = (int)Math.Floor(t * 30f + 1e-6f);
            float left = -Meta.Ox + 2f;

            // 尾端散出的虚划：摇曳、闪烁，落后时冷却
            PxProjectileLib.Beat(t, D, 14, S, r => r.Range(0.18f, 0.3f), (age, life, r, idx) =>
            {
                float k = age / life;
                float x0 = -L * 0.8f - age * r.Range(150f, 230f);
                float len = r.Range(3f, 7f) * (1f - k * 0.5f);
                float y = 0.5f + (float)Math.Sin(x0 * 0.25f + ph * PxMath.TAU * 2f) * (0.5f + k * 1.5f)
                    + r.Range(-0.6f, 0.6f) * k;
                if (x0 - len < left || PxMath.Rand(fr, r.Int(0, 999)) < k * 0.5f) return;
                uint c = k < 0.3f ? _c[5] : k < 0.6f ? _c[4] : _c[3];
                p.Line(x0, y, x0 - len, y, c);
                if (k < 0.4f) p.Glow(x0 - len / 2f, y, 4f, _c[4], 0.3f * (1f - k));
            });

            // 束身：白芯外环，圆头后最粗、收成一线；脉冲向后跑，光 shimmer 时边缘略散
            p.Shade(-L - 1f, -5f, 4f, 6f, (x, y, o) =>
            {
                float d = -x + 3f, u = d / (L + 3f);
                if (u < 0f || u > 1f) return;
                float head = d < 3f
                    ? (float)Math.Sqrt(Math.Max(0f, 1f - ((3f - d) / 3f) * ((3f - d) / 3f)))
                    : 1f;
                float w = (3.4f * (float)Math.Pow(1f - u, 0.9f) + 0.5f) * head
                    * (1f + 0.08f * (float)Math.Sin(d * 0.9f - ph * PxMath.TAU * 4f));
                float v = Math.Abs(y - 0.5f) / w;
                if (v > 1.2f) return;
                if (v > 1f && (u > 0.5f || PxMath.Rand((int)Math.Floor(x), fr) > 0.6f)) return;
                float pulse = (((d * 0.05f - ph * 3f) % 1f) + 1f) % 1f < 0.12f ? 1f : 0f;
                int lvl = v < 0.22f ? (u < 0.6f ? 7 : 6)
                    : v < 0.45f ? 6 - (u > 0.5f ? 1 : 0)
                    : v < 0.72f ? 4 : v <= 1f ? 3 : 2;
                o.C = _c[Math.Min(7, lvl + (v < 0.72f ? (int)pulse : 0))];
            });

            // 绕芯螺旋的火星：近侧一颗亮的，后面一颗暗的
            foreach (float s in new[] { 0f, (float)Math.PI })
            {
                for (float d = 2f; d < L * 0.7f; d += 1f)
                {
                    float a = d * 0.45f - ph * PxMath.TAU * 3f + s;
                    float y = 0.5f + (float)Math.Sin(a) * (2.2f * (1f - d / L) + 0.6f);
                    if ((float)Math.Cos(a) > 0.3f)
                        p.Dot(-d, y, (float)Math.Cos(a) > 0.8f ? PxColor.White : _c[6]);
                }
            }

            // 头部反光闪烁，再加光
            float g = 0.75f + 0.25f * (float)Math.Sin(ph * PxMath.TAU * 2f);
            PxSim.Sparkle(p, 1f, 0.5f, 3f + (float)Math.Round(g * 2f), _c[6], _c[4], 0.5f);
            p.GlowLine(1f, 0.5f, -L, 0.5f, 9f, _c[3], 0.4f);
            p.Glow(-2f, 0.5f, 20f, _c[3], 0.5f * g);
            p.Glow(1f, 0.5f, 6f, PxColor.White, 0.25f);
        }
    }
}
