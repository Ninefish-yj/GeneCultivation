using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风裂·Wind Shear（px-tech-fenglie）：风束二股撕裂特效。
    /// 现象母题：一道风束被向两边撕开，分成上下两股撇开打卷；猛撕瞬间白闪定格 + 小震屏 + 裂口火星，
    /// 两股风束反向撇开、边缘断成短刮痕，收尾分头散去。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画风束、撇开流线、裂口火星、速度线、白闪冲击帧等纯特效形状。
    /// 176×88、原点 (24,72)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFenglie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenglie", "风裂·Wind Shear", 176, 88, 24, 72, 1.0f, 30, "ground");

        private const float Form = 0.18f;
        private const float TearAt = 0.42f;
        private const float Gone = 1.00f;
        private const float Sx = 20f;    // 撕裂中点
        private const float Sy = -12f;
        private const float Reach = 90f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechFenglie(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[] { _hot[0], _hot[2], _hot[3], _hot[5] };
            _seed = seed * 23 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 起手：一条完整斜掠风束（三条平行细线）
            if (_t < Form)
            {
                float u = _t / Form;
                for (int k = 0; k < 3; k++)
                {
                    float off = (k - 1) * 2f;
                    p.Line(-14f, -8f + off, 110f, -16f + off,
                        k == 1 ? _hot[1] : _hot[3], 0.50f + 0.35f * u);
                }
            }
            else if (_t < TearAt)
            {
                // 攥紧段：风束被拉得绷紧，中段微微下压
                for (int k = 0; k < 3; k++)
                {
                    float off = (k - 1) * 2.2f;
                    p.Line(-14f, -9f + off, 110f, -15f + off,
                        k == 1 ? _hot[2] : _hot[3], 0.62f);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, TearAt, 0.18f, 2.2f, _seed + 21, out float shx, out float shy);

            // 1) 撕裂后：上下两股风束撇开打卷
            if (t >= TearAt) DrawSplitStreams(p, t, shx, shy);

            // 2) 裂口定格白闪
            PxStick.Impact(p, Sx + shx, Sy + shy, t, TearAt, 16f, 0.92f, _hot[0], _hot[2], _hot[1],
                _seed + 31, 9, 0.20f);

            // 3) 裂口火星：上扇、下扇两撮
            PxStick.Sparks(p, Sx, Sy, t, TearAt + 0.02f, 0.40f, 10, -2.80f, -0.50f, 30f, 95f, 120f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
            PxStick.Sparks(p, Sx, Sy, t, TearAt + 0.02f, 0.40f, 10, 0.50f, 2.80f, 30f, 95f, 120f,
                _seed + 42, _spark, 1f, 1.3f, -1f);

            // 4) 撕裂方向速度线：上挑 / 下压两束
            if (t > TearAt && t < TearAt + 0.16f)
            {
                float k = 1f - PxMath.Seg(t, TearAt + 0.04f, TearAt + 0.16f);
                PxStick.SpeedLines(p, Sx, Sy, -0.6f, -0.8f, 26f, 10f, 5, _seed + 51, _hot[3], 0.60f * k);
                PxStick.SpeedLines(p, Sx, Sy, 0.6f, 0.8f, 26f, 10f, 5, _seed + 52, _hot[3], 0.60f * k);
            }
        }

        /// <summary>半股风束位置：u 0→1，h=-1 上撇开 / h=+1 下撇开。</summary>
        private static void HalfAt(float u, float h, float off, out float x, out float y)
        {
            x = Sx + Reach * u;
            y = Sy + h * (6f * u + 8f * u * u) + off * 0.4f;
        }

        /// <summary>两股反向撇开：边缘毛糙断段，末段散成短刮痕。</summary>
        private void DrawSplitStreams(PxPainter p, float t, float shx, float shy)
        {
            float v = PxMath.Clamp((t - TearAt) / (Gone - TearAt));
            float spread = 1f + 0.5f * v;
            float a = 0.70f * (1f - v);
            if (a <= 0.02f) return;

            foreach (float h in new[] { -1f, 1f })
            {
                for (int k = 0; k < 2; k++)
                {
                    float off = (k - 0.5f) * 3f;
                    float px = 0f, py = 0f;
                    for (int s = 1; s <= 10; s++)
                    {
                        float uu = s / 10f;
                        float x, y;
                        HalfAt(uu, h * spread, off, out x, out y);
                        // 毛糙边：随机断段
                        if (PxMath.Rand((int)Math.Round(x), k, (int)h * 77) < 0.16f) { px = x; py = y; continue; }
                        uint col = k == 0 ? _hot[2] : _hot[3];
                        p.Line(px, py, x, y, col, a * (1f - 0.3f * uu));
                        px = x; py = y;
                    }
                }
            }

            // 裂口边短刮痕
            for (int i = 0; i < 7; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float gx = Sx + side * (2f + 4f * PxStick.H(_seed, i, 61));
                float gy = Sy + side * PxStick.HS(_seed, i, 62) * 3f;
                float len = 3f + 3f * PxStick.H(_seed, i, 63);
                float ang = side * (0.4f + 0.5f * PxStick.H(_seed, i, 64));
                p.Line(gx, gy, gx + (float)Math.Cos(ang) * len, gy + (float)Math.Sin(ang) * len,
                    _hot[4], 0.55f * a);
            }

            // 裂口崩起的暖灰尘点：反向短散
            for (int i = 0; i < 9; i++)
            {
                float age = t - TearAt;
                float life = 0.30f + 0.12f * PxStick.H(_seed, i, 71);
                if (age <= 0f || age > life) continue;
                float k = 1f - age / life;
                float side = i % 2 == 0 ? -1f : 1f;
                float x = Sx + side * (4f + 12f * age);
                float y = Sy + 14f * age * age + side * 4f * age;
                p.Dot(x + shx, y + shy, _hot[3], 0.6f * k);
            }
        }
    }
}
