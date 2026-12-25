using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜·Counter Ripple（px-tech-fanlan）：纯特效形状层。
    /// 水纹内收再反震推回：身前波纹齐齐一缩，随即猛地朝前荡开一圈，把迎面力道原路推回。
    /// 140×100、原点 (70,76)、1.5s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechFanlan : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 100;
        public const int FrameOx = 70;
        public const int FrameOy = 76;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fanlan", "回澜·Counter Ripple",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float InEnd = 0.65f;
        private const float BlastAt = 0.65f;
        private const float FadeStart = 1.10f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _waves = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechFanlan() : this(null, 73) { }

        public PxTechFanlan(uint[] palette = null, int seed = 73)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#061420"), PxColor.Hex("#0C2A3C"), PxColor.Hex("#14455C"),
                PxColor.Hex("#206380"), PxColor.Hex("#3387AA"), PxColor.Hex("#5DB0CF"),
                PxColor.Hex("#A8DDEC"), PxColor.White
            }, 8);
            _seed = seed * 19 + 7;

            // 反震出去的两圈波纹：定帧后脚推出
            _waves.Add(0f, 0f, 5f, 26f, 0.80f, 2, 3.6f, 0.95f, 0.20f, 0.30f, delay: BlastAt);
            _waves.Add(0f, 0f, 5f, 31f, 0.85f, 2, 3.8f, 0.80f, 0.16f, 0.28f, delay: BlastAt + 0.18f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _waves.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Disc(0f, 1.2f, 12f, _c[1], 0.26f * fade);
            _waves.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            // 内收段：三圈波纹齐齐压向中心，径向水脉被往里拽
            float uIn = PxMath.Seg(t, 0.20f, InEnd);
            if (t < InEnd + 0.05f)
            {
                for (int j = 0; j < 3; j++)
                {
                    float rr = 22f - 16f * uIn + j * 3f;
                    if (rr < 3f) continue;
                    PxWaterLib.Ring(p, 0f, 0f, rr, 0.24f, 0.55f * (1f - 0.18f * j) * fade, _c,
                        new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + j });
                }
                // 向心水脉
                for (int i = 0; i < 12; i++)
                {
                    float a = i * PxMath.TAU / 12f;
                    float rrOuter = 20f + 3f * PxStick.H(_seed, i, 71);
                    float len = (rrOuter - 6f) * (0.5f + 0.5f * uIn);
                    float x0 = (float)Math.Cos(a) * rrOuter;
                    float y0 = (float)Math.Sin(a) * rrOuter * 0.26f;
                    float x1 = (float)Math.Cos(a) * (rrOuter - len);
                    float y1 = (float)Math.Sin(a) * (rrOuter - len) * 0.26f;
                    p.Line(x0, y0, x1, y1, _c[4], 0.45f * uIn * fade);
                }
            }

            // 反震定帧：中心一亮，白浪峰朝前荡开
            float blast = PxMath.Seg(t, BlastAt, BlastAt + 0.12f);
            if (blast > 0.02f)
            {
                p.Glow(0f, 0f, 10f, _c[5], 0.30f * blast * fade);
                p.Dot(0f, 0f, PxColor.White, 0.85f * blast * fade);
                PxStick.Impact(p, 0f, 0f, t, BlastAt, 13f, 0.50f,
                    PxColor.White, _c[4], _c[3], _seed + 41, 8, 0.18f);
            }

            // 余韵：反震后几粒被推出去的水珠
            for (int i = 0; i < 6; i++)
            {
                float age = t - (BlastAt + 0.05f + i * 0.05f);
                if (age < 0f || age > 0.7f) continue;
                float k = 1f - age / 0.7f;
                float a = i * PxMath.TAU / 6f + 0.3f;
                float rr = 6f + 16f * age;
                p.Dot((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr * 0.26f, _c[6], 0.50f * k * fade);
            }
        }
    }
}
