using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 祝福（上游 holy/blessing）：一道柔光锥从头顶罩下，光里碎钻缓缓飘落、闪烁，落到头肩处熄灭。
    /// 80×128、原点 (40,108)、时长 3s 循环、地面背景。
    /// 上游此处含 actor 骨骼与头肩受光层；本移植仅画特效层（光锥、光线、地面光池、悬浮微粒），人物层未移植。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlessing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("blessing", "祝福", 80, 128, 40, 108, 3f, 30, "ground");

        private const float Top = -108f;
        private const float T = 3f;

        // 光锥里的几条光柱：偏移、宽度、循环次数、相位
        private static readonly float[][] Rays =
        {
            new[] { -0.62f, 0.16f, 1f, 0.3f },
            new[] { -0.20f, 0.20f, 2f, 1.7f },
            new[] { 0.22f, 0.14f, 1f, 4.1f },
            new[] { 0.60f, 0.18f, 2f, 2.6f }
        };

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxBlessing(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private static float HalfW(float y)
        {
            return PxMath.Lerp(5f, 20f, (y - Top) / -Top);
        }

        // 光锥在横向归一化位置 q 处的亮度，几条光柱各自闪一个整数次循环
        private float Ray(float q, float t)
        {
            float I = 0.3f * Math.Max(0f, 1f - q * q);
            for (int k = 0; k < Rays.Length; k++)
            {
                float o = Rays[k][0], w = Rays[k][1], kk = Rays[k][2], ph = Rays[k][3];
                float d = (q - o) / w;
                I += (float)Math.Exp(-d * d) * (0.55f + 0.45f * (float)Math.Sin((t / T) * PxMath.TAU * kk + ph)) * 0.6f;
            }
            return I * PxMath.Smooth(1.25f, 0.75f, Math.Abs(q));
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            // 光锥：柔光大底，里面透着一层淡金雾
            p.Each(-24f, Top, 24f, 0.5f, (x, y, sx, sy) =>
            {
                float I = Ray(x / HalfW(y), t) * (0.6f + 0.4f * PxMath.Smooth(Top, 0f, y));
                if (I < 0.02f) return;
                p.BlendPx(sx, sy, _c[6], I * 0.13f);
                p.Add(sx, sy, _c[4], I * 0.22f);
            });
            // 其中两条光柱收成细线，光缓缓沿柱下行
            for (int ri = 1; ri <= 2; ri++)
            {
                float o = Rays[ri][0], k = Rays[ri][2], ph = Rays[ri][3];
                for (float y = Top; y < -1f; y++)
                {
                    float pulse = 0.5f + 0.5f * (float)Math.Sin(y * 0.11f - (t / T) * PxMath.TAU * 3f + ph);
                    float a = (0.1f + 0.45f * pulse) * (0.5f + 0.5f * (float)Math.Sin((t / T) * PxMath.TAU * k + ph))
                        * PxMath.Smooth(Top, Top + 20f, y);
                    p.Dot(o * HalfW(y), y, pulse > 0.85f ? PxColor.White : _c[6], a);
                }
            }
            p.Glow(0f, -4f, 30f, _c[4], 0.22f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            // 地面接住光：一道亮线与一摊渐散进石面的光
            for (int y = 0; y <= 3; y++)
                for (int x = -24; x <= 24; x++)
                {
                    float u = (float)Math.Sqrt((x / 24f) * (x / 24f) + (y / 4f) * (y / 4f));
                    if (u >= 1f) continue;
                    uint c = u < 0.3f ? (y != 0 ? _c[5] : PxColor.White) : u < 0.6f ? _c[5] : u < 0.85f ? _c[4] : _c[3];
                    float a = y == 0 ? (float)Math.Sqrt(1f - u) : (1f - u) * 0.7f;
                    p.Dot(x, y, c, a);
                }
            // 光里悬浮的细尘，只在被光柱照到处显形
            PxPickupLib.Cycle(t, T, 16, _seed + 9, g => g.Range(1.2f, 2.4f), (age, life, R, i) =>
            {
                float u = age / life;
                float y = Top + 10f + R.Range(0f, 90f) + u * R.Range(6f, 14f);
                float q = R.Range(-1f, 1f);
                float x = q * HalfW(y) + (float)Math.Sin(age * 1.7f + q * 5f) * 1.5f;
                float k = (float)Math.Sin(u * (float)Math.PI) * Ray(q, t);
                if (k > 0.12f) p.Dot(x, y, k > 0.45f ? PxColor.White : _c[6], Math.Min(1f, k * 2.2f));
            });
        }
    }
}
