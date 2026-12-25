using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 坠雨·Falling Drop（px-tech-zhuiyu）：纯特效形状层。
    /// 指尖一小团水在半空散开，几滴雨珠先后坠下，落在人头肩处炸开一圈浅白水花；淋湿的地方拖得人脚步发沉。
    /// 136×100、原点 (100,36)、1.3s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechZhuiyu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 100;
        public const int FrameOx = 100;
        public const int FrameOy = 36;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhuiyu", "坠雨·Falling Drop",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GatherEnd = 0.18f;
        private const float FallEnd = 0.72f;
        private const float Settle = 1.05f;
        private const float TX = -14f, TY = -2f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly PxWaterLib.Drops _drops = new PxWaterLib.Drops { Sy = 0.22f, G = 820f };
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechZhuiyu() : this(null, 57) { }

        public PxTechZhuiyu(uint[] palette = null, int seed = 57)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _r = new PxMath.Rng(seed * 7 + 3);
            _seed = seed * 13 + 5;
            _drops.OnLand = OnLand;
        }

        private void OnLand(PxWaterLib.Drop d)
        {
            _rings.Add(d.X, d.Z, 0.6f, 2.2f + d.S, 0.34f, n: 1, k: 0.8f, hot: 0.06f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _drops.Update(dt);
            _rings.Update(dt);

            // 五滴先后坠下，间隔几帧
            for (int i = 0; i < 5; i++)
            {
                float at = GatherEnd + i * 0.09f;
                if (_t >= at && _t - dt < at)
                {
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = TX + _r.Range(-6f, 6f),
                        Z = _r.Range(-2f, 2f),
                        H = 24f + _r.Range(0f, 6f),
                        VX = _r.Range(-8f, 8f),
                        VZ = _r.Range(-4f, 4f),
                        VH = -30f,
                        S = i % 2 == 0 ? 3 : 2,
                        Life = 1.1f
                    });
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 落点一片被淋湿的浅湿痕
            p.Ellipse(TX, TY + 1f, 9f, 3.4f, _c[1], 0.26f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 拢水：一小团水悬在目标上方，慢慢抿紧
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Glow(TX, TY - 24f, 7f, _c[4], 0.28f * k);
                p.Disc(TX, TY - 24f, 3f + 1.6f * k, _c[3], 0.40f * k);
                p.Circle(TX, TY - 24f, 1.8f, _c[6], 0.85f * k);
                p.Dot(TX - 0.4f, TY - 24.4f, PxColor.White, 0.9f * k);
            }

            // 2) 坠滴：雨滴下落（前层画亮头）
            _drops.Draw(p, _c, "front");

            // 3) 命中定格：触地白闪小爆 + 上溅水花
            PxStick.Impact(p, TX, TY, t, FallEnd - 0.18f, 10f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.22f);
            PxStick.Sparks(p, TX, TY, t, FallEnd - 0.15f, 0.55f, 12,
                -2.9f, -0.2f, 22f, 80f, 130f, _seed + 41, _drop, 0.6f, 1.2f, -1f);

            // 4) 余韵：落点一点未干的水光，收尾渐隐
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(TX, TY, _c[6], 0.55f * k);
                p.Dot(TX - 0.3f, TY - 0.3f, PxColor.White, 0.5f * k);
            }
        }
    }
}
