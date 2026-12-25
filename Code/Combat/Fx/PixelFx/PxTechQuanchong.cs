using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泉涌·Spring Surge（px-tech-quanchong）：纯特效形状层。
    /// 脚下忽然涌起泉眼，水柱一涌一歇，翻着白沫往外冒；站在泉水里的人被泡得双脚发软。
    /// 176×120、原点 (88,88)、2.4s、30fps、落点地面锚点。
    /// </summary>
    public sealed class PxTechQuanchong : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-quanchong", "泉涌·Spring Surge",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float BulgeEnd = 0.25f;
        private const float SurgeEnd = 1.90f;
        private const float FadeStart = 1.90f;
        private static readonly float[] Bursts = { 0.35f, 0.85f, 1.35f };

        private readonly uint[] _c;
        private readonly PxWaterLib.Drops _drops = new PxWaterLib.Drops { Sy = 0.22f, G = 760f };
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechQuanchong() : this(null, 91) { }

        public PxTechQuanchong(uint[] palette = null, int seed = 91)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;
            _drops.OnLand = OnLand;
        }

        private void OnLand(PxWaterLib.Drop d)
        {
            _rings.Add(d.X, d.Z, 0.6f, 2.4f + d.S, 0.34f, n: 1, k: 0.75f, hot: 0.05f);
        }

        // 水柱高度：三涌三歇，每涌一次冲高回落
        private float ColumnH()
        {
            float h = 0f;
            foreach (float b in Bursts)
            {
                float age = _t - b;
                if (age < 0f || age > 0.42f) continue;
                float u = age / 0.42f;
                h = Math.Max(h, 30f * (float)Math.Sin(Math.PI * u) * (1f - 0.25f * u));
            }
            return h;
        }

        public void Update(float dt)
        {
            _t += dt;
            _drops.Update(dt);
            _rings.Update(dt);

            // 涌峰处向上溅出水沫
            float h = ColumnH();
            if (h > 18f && _r.Chance(0.55f))
            {
                for (int i = 0; i < 2; i++)
                {
                    float a = _r.Range(-2.6f, -0.5f);
                    float v = _r.Range(30f, 80f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = _r.Range(-3f, 3f),
                        Z = _r.Range(-2f, 2f),
                        H = h,
                        VX = (float)Math.Cos(a) * v,
                        VZ = (float)Math.Sin(a) * v * 0.4f,
                        VH = _r.Range(60f, 130f),
                        S = _r.Chance(0.4f) ? 2 : 1,
                        Life = 0.9f
                    });
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 泉眼周围一片浅水
            p.Disc(0f, 1.2f, 16f, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.6f, 19f, 5f, _c[2], 0.16f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float h = ColumnH();
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            // 泉眼口：一圈暗蓝湿边
            p.Ellipse(0f, 1f, 6f, 2.4f, _c[0], 0.60f * fade);

            if (h > 1f)
            {
                // 水柱：外缘暗蓝 → 中段蓝 → 亮芯，顶部白沫
                for (float x = -4f; x <= 4f; x += 1f)
                {
                    float rough = PxMath.Noise(x * 1.7f - t * 6f, _seed + 1);
                    float top = h * (0.86f + 0.14f * rough);
                    p.Line(x, 0f, x, -top, _c[2], 0.70f);
                    if (Math.Abs(x) <= 2f) p.Line(x, 0f, x, -top, _c[4], 0.75f);
                    if (Math.Abs(x) <= 1f) p.Line(x, 0f, x, -top, _c[6], 0.55f);
                }

                // 翻涌白沫：泉口一团泡
                for (int i = 0; i < 5; i++)
                {
                    float bx = PxStick.HS(_seed, i, 51) * 6f;
                    float by = -2f - 2f * PxStick.H(_seed, i, 52);
                    float rr = 1.8f + 1.6f * PxStick.H(_seed, i, 53);
                    PxWaterLib.Billow(p, bx, by, rr, _c, 0.80f * fade);
                }
            }

            _drops.Draw(p, _c, "front");

            // 歇涌时水面浮泡
            for (int i = 0; i < 6; i++)
            {
                float age = t - (0.40f + i * 0.16f);
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float bx = PxStick.HS(_seed, i, 71) * 12f;
                float by = PxStick.HS(_seed, i, 72) * 2f;
                p.Circle(bx, by, 1.0f, _c[5], 0.45f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.45f * k * fade);
            }

            // 起手：泉眼先鼓出一团暗水
            float bulb = 1f - PxMath.Smooth(0.05f, BulgeEnd, t);
            if (bulb > 0.02f)
            {
                p.Glow(0f, 0f, 6f, _c[3], 0.22f * bulb * fade);
                p.Dot(0f, 0f, _c[6], 0.5f * bulb * fade);
            }

            // 收尾：泉心留一点未散水光
            if (fade <= 0.05f) p.Dot(0f, 0f, _c[5], 0.5f);
        }
    }
}
