using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 平心·Still Heart（px-tech-pingxin）：Boon·Utility 自身增益·三阶。
    /// 现象：胸中红光沉下去，绕身的热雾向内收成一条紧亮的光边，然后熄灭。
    /// 四拍：起手 0–0.50s 红光团两拍明显搏动、表面亮暗环交替 / 主体 0.50–1.05s 第二拍后
    ///      球体不均匀地瘪下去（出凹陷、漏出暗红丝）/ 收束 1.05–1.50s 收成一团短细红核
    ///      / 余韵 1.50–2.0s 化为一条横向平静暗红细带，只留一圈很淡的余温。
    /// 造型全自绘：球体逐点扰动半径、不保持正圆；雾团半透软盘内收；不画闭合符号、不做盾壳、不上火舌。
    /// 104×96、原点 (52,84)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechPingxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-pingxin", "平心·Still Heart",
            104, 96, 52, 84, 2.0f, 30, "ground");

        private const float Deflate = 1.05f;
        private const float Band = 1.50f;
        private const float Gone = 2.00f;
        private const float Cy = -17f;

        private readonly uint[] _hot;
        private readonly uint _soot;
        private readonly float[][] _wisp;
        private readonly float[][][] _leak;
        private float _t;

        public PxTechPingxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#3A1008");

            var r = new PxMath.Rng(seed * 17 + 5);
            // 收束前绕身的雾边抖动点
            _wisp = new float[14][];
            for (int i = 0; i < _wisp.Length; i++)
            {
                float a = (i / 10f) * PxMath.TAU + r.Range(-0.2f, 0.2f);
                _wisp[i] = new[]
                {
                    (float)Math.Cos(a), (float)Math.Sin(a),
                    r.Range(0.85f, 1.12f), r.Range(0f, PxMath.TAU)
                };
            }

            // 瘪下去时漏出的两缕暗红丝：端点固定，随球一起淡掉
            _leak = new float[2][][];
            for (int i = 0; i < 2; i++)
            {
                float sx = i == 0 ? -1f : 1f;
                _leak[i] = new[]
                {
                    new[] { sx * 5f, Cy - 1f },
                    new[] { sx * (7f + r.Range(1f, 2f)), Cy + r.Range(-3f, 3f) },
                    new[] { sx * (8f + r.Range(1f, 2f)), Cy + r.Range(-4f, 4f) }
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // —— 绕身热雾：自外往里塌，比球先一步收束 ——
            if (_t < Deflate + 0.05f)
            {
                float u = PxMath.Smooth(0.22f, Deflate, _t);
                float r = PxMath.Lerp(17f, 8f, u);
                float mistK = 0.30f * PxMath.Smooth(0f, 0.18f, _t)
                    * (1f - PxMath.Smooth(Deflate, Band, _t));
                if (mistK > 0.02f)
                {
                    p.Disc(0f, Cy, r, _hot[5], mistK);
                    for (int i = 0; i < _wisp.Length; i++)
                    {
                        var w = _wisp[i];
                        float wx = w[0] * r * w[2];
                        float wy = Cy + w[1] * r * 0.62f * w[2];
                        float wob = (float)Math.Sin(_t * 3.1f + w[3]) * 0.8f;
                        p.Dot(wx + wob, wy, _hot[4], mistK * 0.95f);
                    }
                }
            }

            // —— 红光团：两拍搏动 → 不均匀瘪下；逐点扰动半径，不保持正圆 ——
            float ballK = PxMath.Smooth(0f, 0.12f, _t)
                * (1f - PxMath.Smooth(Deflate, Band, _t));
            if (ballK > 0.02f && _t < Band)
            {
                float beat1 = PxMath.Bump(_t, 0.12f, 0.50f);
                float beat2 = PxMath.Bump(_t, 0.58f, 0.95f);
                float pulse = Math.Max(beat1, beat2);
                float def = PxMath.Smooth(Deflate, Band, _t);

                float rx = PxMath.Lerp(7.5f, 3.2f, def);
                float ry = PxMath.Lerp(8.5f, 1.6f, def);
                float swell = 1f + 0.12f * pulse;

                p.Disc(0f, Cy, rx * 0.72f * swell, _hot[4], 0.30f * ballK);
                p.Glow(0f, Cy, rx * 0.6f * swell, _hot[3], 0.18f * ballK);

                // 边缘一圈：亮暗环交替（搏动纹理），半径按噪声/单侧凹陷扰动
                for (int i = 0; i < 24; i++)
                {
                    float a = (i / 24f) * PxMath.TAU;
                    float dent = (float)Math.Cos(a) < -0.4f ? 0.78f : 1f; // 左侧凹进去
                    float rr = rx * swell * dent * (1f + 0.16f * PxMath.Noise(a * 3f + 5f, 31));
                    float ex = (float)Math.Cos(a) * rr;
                    float ey = Cy + (float)Math.Sin(a) * ry * swell;
                    bool bright = (PxMath.Hash(i, 711) & 1) == 0;
                    p.Dot(ex, ey, bright ? _hot[1] : _hot[5], 0.85f * ballK);
                    p.Dot(ex * 0.86f, Cy + (ey - Cy) * 0.86f, _hot[2], 0.5f * ballK);
                }
                p.Px(0f, Cy, _hot[2]);

                // 瘪下时漏出的暗红丝
                if (def > 0.25f)
                {
                    for (int i = 0; i < _leak.Length; i++)
                        PxBrushBlood.VeinPoly(p, _leak[i], ballK * 0.7f * def, _hot);
                }
            }

            // —— 余韵：收成一条横向平静暗红细带 + 一圈很淡的余温 ——
            float bandK = PxMath.Smooth(Band, Band + 0.15f, _t)
                * (1f - PxMath.Smooth(Gone - 0.30f, Gone, _t));
            if (bandK > 0.02f)
            {
                p.Glow(0f, Cy + 2f, 5.5f, _hot[5], 0.14f * bandK);
                p.Line(-4.5f, Cy + 2f, 4.5f, Cy + 2f, _hot[4], 0.80f * bandK);
                p.Line(-3.5f, Cy + 3f, 3.5f, Cy + 3f, _hot[5], 0.55f * bandK);
                p.Px(-2f, Cy + 2f, _hot[3]);
                p.Px(2.5f, Cy + 2f, _hot[3]);
            }

            // 落地一点暗红余温
            PxCharBrush.Patch(p, 0f, -1f, 6f, 1.4f, 217, _soot, _soot, _hot[5],
                0.08f + 0.10f * bandK);
        }
    }
}
