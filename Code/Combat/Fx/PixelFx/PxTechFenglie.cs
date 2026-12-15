using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风裂·Wind Shear（px-tech-fenglie）：Hex·Debuff/Burst，焚风律·四阶。
    /// 现象：一道风被从中间撕开成两股——起手一条完整风束斜掠，中段中央撕出明显缺口，
    /// 两半各自向相反方向撇开并开始打卷（边缘毛糙、有断开的短刮痕），末段两股分头散去。
    /// 造型全自绘：风是透明的，只用 1px 流线、卷曲弧、断开短刮痕与暖灰尘点表达；
    /// 禁把撕裂画成棕色柱 / 实心块。176×88、原点 (24,72)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFenglie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenglie", "风裂·Wind Shear", 176, 88, 24, 72, 1.0f, 30, "ground");

        private const float Form = 0.20f;
        private const float Tear = 0.60f;
        private const float Gone = 1.00f;
        private const float Sx = 58f;   // 撕裂中点
        private const float Sy = -10f;
        private const float Reach = 56f;

        private struct Scratch
        {
            public float X, Y, Len, Ang, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly Scratch[] _tears;
        private readonly float[] _moteX, _moteY, _moteV, _moteLife, _moteSize;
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
            _dust = PxBrushGust.DustRamp();

            var r = new PxMath.Rng(seed * 23 + 9);
            // 裂口边的短刮痕：贴在撕裂中点两侧，方向顺着撇开方向
            _tears = new Scratch[7];
            for (int i = 0; i < _tears.Length; i++)
            {
                float h = i % 2 == 0 ? -1f : 1f;
                _tears[i] = new Scratch
                {
                    X = Sx + h * r.Range(2f, 6f),
                    Y = Sy + h * r.Range(-3f, 3f),
                    Len = r.Range(3f, 6f),
                    Ang = h * r.Range(0.4f, 0.9f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 裂口崩起的暖灰尘点
            int n = 9;
            _moteX = new float[n]; _moteY = new float[n]; _moteV = new float[n];
            _moteLife = new float[n]; _moteSize = new float[n];
            for (int i = 0; i < n; i++)
            {
                _moteX[i] = Sx + r.Range(-4f, 4f);
                _moteY[i] = Sy + r.Range(-4f, 4f);
                _moteV[i] = r.Range(10f, 22f) * (i % 2 == 0 ? -1f : 1f);
                _moteLife[i] = r.Range(0.30f, 0.42f);
                _moteSize[i] = r.Range(1.0f, 1.6f);
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：本条风体全在前层流线表达，背层留空。</summary>
        public void DrawBack(PxPainter p) { }

        /// <summary>半股风的卷弧位置：u 0→1，h=-1 上撇开 / h=+1 下撇开。</summary>
        private static void HalfAt(float u, float h, float off, out float x, out float y)
        {
            x = Sx + Reach * u;
            y = Sy + h * (6f * u + 8f * u * u) + off * 0.4f;
        }

        public void Draw(PxPainter p)
        {
            // —— 起手：一条完整的斜掠风束，三条平行细线 ——
            if (_t < Form)
            {
                float u = _t / Form;
                for (int k = 0; k < 3; k++)
                {
                    float off = (k - 1) * 2f;
                    p.Line(2f, -4f + off, 116f, -16f + off,
                        k == 1 ? _hot[1] : _hot[3], 0.55f + 0.35f * u);
                }
            }

            // —— 中段：中央撕出缺口，两半反向撇开并打卷，边缘断开短刮痕 ——
            if (_t >= Form && _t < Tear)
            {
                float u = PxMath.Clamp((_t - Form) / (Tear - Form));
                foreach (float h in new[] { -1f, 1f })
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float off = (k - 1f) * 2.4f;
                        float px = 0f, py = 0f;
                        for (int s = 1; s <= 10; s++)
                        {
                            float uu = s / 10f;
                            float x, y;
                            HalfAt(uu, h, off, out x, out y);
                            // 毛糙边：随机断段
                            if (PxMath.Rand((int)Math.Round(x), k, (int)h * 77) < 0.16f) { px = x; py = y; continue; }
                            uint col = k == 1 ? _hot[2] : _hot[3];
                            p.Line(px, py, x, y, col, (0.60f + 0.30f * u) * (1f - 0.3f * uu));
                            px = x; py = y;
                        }
                    }
                }

                // 裂口短刮痕
                foreach (var sc in _tears)
                {
                    float x2 = sc.X + (float)Math.Cos(sc.Ang) * sc.Len;
                    float y2 = sc.Y + (float)Math.Sin(sc.Ang) * sc.Len;
                    p.Line(sc.X, sc.Y, x2, y2, _dust[0], 0.60f * u);
                }
            }

            // —— 末段：两股分头散去，断成短条纹，尘点落开 ——
            if (_t >= Tear)
            {
                float v = PxMath.Clamp((_t - Tear) / (Gone - Tear));
                float spread = 1f + 0.5f * v;
                float a = 0.70f * (1f - v);
                foreach (float h in new[] { -1f, 1f })
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float off = (k - 0.5f) * 3f;
                        // 两段断开的短刮痕，随撇开方向走远
                        float x1, y1, x2, y2;
                        HalfAt(0.45f, h * spread, off, out x1, out y1);
                        HalfAt(0.70f, h * spread, off, out x2, out y2);
                        p.Line(x1, y1, x2, y2, _hot[3], a);
                        float x3, y3;
                        HalfAt(0.90f, h * spread, off, out x3, out y3);
                        p.Line(x2, y2, x3, y3, _hot[2], a * 0.8f);
                    }
                }
            }

            // 裂口尘点：反向短散，随后落回
            for (int i = 0; i < _moteX.Length; i++)
            {
                float age = _t - Form;
                if (age < 0f || age > _moteLife[i]) continue;
                float k = 1f - age / _moteLife[i];
                float x = _moteX[i] + _moteV[i] * age;
                float y = _moteY[i] + 14f * age * age;
                PxBrushGust.DustMote(p, x, y, k, _moteSize[i], _dust);
            }
        }
    }
}
