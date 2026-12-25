using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 寒珠·Chill Bead（px-tech-hanzhu）：纯特效形状层。
    /// 一颗凝着寒意的小水珠附在目标肩头不走，悬而不落，周围泛出细密水汽；湿冷顺着衣缝往里钻，被附中的人手脚发慢。
    /// 128×96、原点 (96,34)、1.8s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechHanzhu : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 96;
        public const int FrameOx = 96;
        public const int FrameOy = 34;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-hanzhu", "寒珠·Chill Bead",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float FlyEnd = 0.35f;
        private const float FadeStart = 1.50f;
        private const float HX = -6f, HY = -10f;
        private const float TX = -16f, TY = -20f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechHanzhu() : this(null, 71) { }

        public PxTechHanzhu(uint[] palette = null, int seed = 71)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt)
        {
            _t += dt;
            _mist.Update(dt);

            // 附着后细密水汽从珠旁缓缓升起，错开冒
            for (int i = 0; i < 8; i++)
            {
                float at = 0.45f + i * 0.14f;
                if (_t >= at && _t - dt < at)
                {
                    _mist.Add(TX + _r.Range(-3f, 3f), TY + 2f,
                        _r.Range(-4f, 4f), _r.Range(-10f, -4f),
                        1.6f, _r.Range(3f, 5f), _r.Range(0.6f, 0.9f),
                        _c[4], 0.22f, delay: 0f);
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < FlyEnd) return;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(TX, TY + 3f, 5f, 2.2f, _c[1], 0.22f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 飞附：寒珠从指端飞向目标肩头
            float x = TX, y = TY;
            if (t < FlyEnd)
            {
                float u = PxMath.OutQuad(PxMath.Clamp(t / FlyEnd));
                x = HX + (TX - HX) * u;
                y = HY + (TY - HY) * u;
                p.Line(x + 5f, y, x, y, _c[3], 0.55f * (1f - u));
            }

            // 2) 附着：珠子悬在肩头，随呼吸轻晃，脉动一层冷光
            float attach = 1f - PxMath.Smooth(FlyEnd, FlyEnd + 0.12f, t);
            float pulse = 0.55f + 0.45f * (float)Math.Sin(t * 3.2f);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            p.Glow(x, y, 6f, _c[4], 0.26f * attach * fade);
            p.Circle(x, y, 2.2f, _c[4], 0.70f * attach * fade);
            p.Circle(x, y, 1.5f, _c[6], 0.90f * attach * fade);
            p.Dot(x - 0.5f, y - 0.5f, PxColor.White, 0.9f * pulse * attach * fade);

            // 周围细密水汽
            _mist.Draw(p, _c[5]);

            // 珠旁几点寒意碎光
            for (int i = 0; i < 4; i++)
            {
                float a = t * 1.4f + i * (float)Math.PI / 2f;
                float bx = x + (float)Math.Cos(a) * 4f;
                float by = y + (float)Math.Sin(a) * 3f;
                p.Dot(bx, by, _c[5], 0.40f * attach * fade);
            }

            // 收尾：留一点冷蓝光
            if (fade <= 0.05f) p.Dot(TX, TY, _c[5], 0.5f);
        }
    }
}
