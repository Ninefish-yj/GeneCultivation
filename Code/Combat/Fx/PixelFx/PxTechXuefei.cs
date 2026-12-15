using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 血沸·Blood Boil（px-tech-xuefei）：Boon·自身增益·二阶。
    /// 现象：体表血光一涨，皮肤下红脉短暂透出，热气把衣角掀起来。
    /// 四拍：起手 0–0.18s 胸腹几处先后渗出深红 / 主体 0.18–1.10s 血泡鼓胀、内亮外暗，
    ///      整片红随鼓胀升起一层红雾 / 余韵 1.10–2.0s 血泡破裂成暗红点，几缕红雾与热气散去。
    /// 造型全自绘：血泡走本画笔 + 离散鼓包，热量用细热浪与少量烬屑；self 层不画人形轮廓、
    /// 不勾头肩、不上对称双眼式排布、不画外舔火苗、不画心形。
    /// 112×100、原点 (56,88)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechXuefei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xuefei", "血沸·Blood Boil",
            112, 100, 56, 88, 2.0f, 30, "ground");

        private const float Rise = 0.16f;
        private const float Burst = 1.12f;
        private const float Gone = 2.00f;

        private struct Boil
        {
            public float X, Y, R, T0, Ph;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot;
        private readonly Boil[] _boils;
        private readonly float[][] _mist;
        private readonly float[][] _embers;
        private float _t;

        public PxTechXuefei(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };
            _soot = PxColor.Hex("#3A1008");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 五处血泡：错开高度、左右不对称，不排成对称两点
            _boils = new Boil[5];
            for (int i = 0; i < _boils.Length; i++)
            {
                float x = i switch
                {
                    0 => -13.0f, 1 => 11.0f, 2 => -3.0f, 3 => 14.0f, _ => -14.5f
                };
                float y = i switch
                {
                    0 => -24f, 1 => -27f, 2 => -14f, 3 => -10f, _ => -5f
                };
                _boils[i] = new Boil
                {
                    X = x + r.Range(-1.2f, 1.2f),
                    Y = y + r.Range(-1.5f, 1.5f),
                    R = r.Range(2.5f, 3.4f),
                    T0 = 0.06f + i * 0.08f,
                    Ph = r.Range(0f, PxMath.TAU)
                };
            }

            // 中段升起的红雾散点：绕胸腹一团软红，内密外疏
            _mist = new float[12][];
            for (int i = 0; i < _mist.Length; i++)
            {
                float a = (i / 14f) * PxMath.TAU + r.Range(-0.25f, 0.25f);
                _mist[i] = new[]
                {
                    (float)Math.Cos(a), (float)Math.Sin(a),
                    r.Range(0.78f, 1.06f), r.Range(0f, PxMath.TAU)
                };
            }

            // 三颗错峰上飘烬屑
            _embers = new float[3][];
            for (int i = 0; i < _embers.Length; i++)
                _embers[i] = new[]
                {
                    r.Range(-6f, 6f), 0.85f + i * 0.32f,
                    r.Range(10f, 18f), r.Range(-3f, 3f)
                };
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>整段包络：慢起手，后期血泡破掉、热气散去。</summary>
        private float Envelope()
        {
            float rise = PxMath.Smooth(0f, Rise, _t);
            float fade = 1f - PxMath.Smooth(Gone - 0.35f, Gone, _t);
            return rise * fade;
        }

        public void DrawBack(PxPainter p)
        {
            // 贴地一小片暗红余温，不铺大炭床
            PxCharBrush.Patch(p, 0f, -1f, 7.5f, 1.6f, 313, _soot, _soot, _hot[4],
                0.10f + 0.14f * Envelope());
        }

        public void Draw(PxPainter p)
        {
            float env = Envelope();
            if (env <= 0.02f) return;

            // —— 中段整片红雾：胸腹一团软红，内亮外暗，不做环、不勾轮廓 ——
            float mistK = env * (1f - PxMath.Smooth(Burst, 1.65f, _t));
            if (mistK > 0.02f)
            {
                p.Glow(0f, -16f, 15f, _hot[4], 0.11f * mistK);
                for (int i = 0; i < _mist.Length; i++)
                {
                    var m = _mist[i];
                    float wob = (float)Math.Sin(_t * 3.3f + m[3]) * 0.9f;
                    float mx = m[0] * 20.5f * m[2] + wob;
                    float my = -16f + m[1] * 15f * m[2];
                    p.Dot(mx, my, _hot[5], 0.45f * mistK);
                }
            }

            // —— 血泡：逐处渗出、鼓胀成 4–7px 鼓包，内亮红、边缘暗，抖动不规整 ——
            for (int i = 0; i < _boils.Length; i++)
            {
                var b = _boils[i];
                float swell = PxMath.Smooth(b.T0, b.T0 + 0.34f, _t);
                float burst = PxMath.Smooth(Burst, 1.55f, _t);
                float k = env * swell * (1f - 0.72f * burst);
                if (k <= 0.03f) continue;

                float wobX = 0.6f * (float)Math.Sin(_t * 5.7f + b.Ph);
                float wobY = 0.5f * (float)Math.Cos(_t * 4.9f + b.Ph);
                float bx = b.X + wobX;
                float by = b.Y + wobY;
                float rad = b.R * (0.68f + 0.32f * swell);

                // 暗边一圈鼓包轮廓点（断续、抖动，不连成体廓）
                for (int j = 0; j < 7; j++)
                {
                    float a = (j / 7f) * PxMath.TAU + b.Ph;
                    float rr = rad * (1f + 0.16f * PxMath.Noise(a * 3f + 5f, 900 + i * 17 + j));
                    p.Dot(bx + (float)Math.Cos(a) * rr, by + (float)Math.Sin(a) * rr,
                        _hot[5], 0.70f * k);
                }
                p.Disc(bx, by, rad * 0.78f, _hot[4], 0.66f * k);
                p.Glow(bx, by, rad * 0.50f, _hot[3], 0.26f * k);
                if (k > 0.45f) p.Px(bx, by, _hot[2]);
                if (k > 0.75f) p.Px(bx + 1f, by - 1f, _hot[1]);
            }

            // —— 末段：泡破留下暗红点，几缕红雾与热气上飘 ——
            if (_t > Burst)
            {
                float rest = 1f - PxMath.Smooth(Burst, 1.75f, _t);
                if (rest > 0.03f)
                {
                    for (int i = 0; i < _boils.Length; i++)
                    {
                        var b = _boils[i];
                        p.Dot(b.X, b.Y, _hot[5], 0.6f * rest);
                        p.Dot(b.X + 0.8f, b.Y - 0.6f, _hot[4], 0.4f * rest);
                    }
                }
            }

            for (int i = 0; i < 3; i++)
            {
                float wx = -6f + i * 6f;
                PxBrushBlood.HeatWisp(p, wx, -10f, env * 0.8f, 400 + i, _t, _spark, 0f);
            }
            for (int i = 0; i < _embers.Length; i++)
            {
                var e = _embers[i];
                float age = _t - e[1];
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 0.55f);
                float lx, ly;
                PxEmberBrush.Fly(e[0], -4f, e[3], -e[2], age, 2f, 10f, out lx, out ly);
                PxEmberBrush.Ember(p, lx, ly, k, 0.9f, _spark, 1f);
            }
        }
    }
}
