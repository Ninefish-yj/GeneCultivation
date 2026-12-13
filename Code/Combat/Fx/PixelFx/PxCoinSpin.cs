using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 金币旋转（上游 pickups/coin-spin）：一枚厚金币立着翻转——浮雕星盘面、侧转时露出齿纹边、
    /// 一道闪光扫过盘面，在自己的阴影上方上下浮动。56×56、原点 (28,48)、时长 1.6s 循环、地面背景。
    /// 悬浮、地面阴影与高光改编自 Sprite Fusion 的开源拾取物
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCoinSpin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("coin-spin", "金币旋转", 56, 56, 28, 48, 1.6f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(32, 32);
        private const float R = 7f, TH = 3f, HOVER = 17f;

        public PxCoinSpin(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1e1206"), PxColor.Hex("#4a2c08"), PxColor.Hex("#86520c"), PxColor.Hex("#c48412"),
                PxColor.Hex("#f0b424"), PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = LoopT();
            float T = Meta.Duration, ph = t / T, th = ph * PxMath.TAU;
            float y = -HOVER - 2f * (float)Math.Sin(ph * PxMath.TAU);
            // 侧转时阴影收窄，升高时阴影变淡
            PxPickupLib.BlobShadow(p, 0f, 2.5f + 4.5f * Math.Abs((float)Math.Cos(th)) + 1.5f * Math.Abs((float)Math.Sin(th)),
                0.85f - (-y - HOVER + 2f) * 0.06f);
        }

        public void Draw(PxPainter p)
        {
            float t = LoopT();
            float T = Meta.Duration, ph = t / T, th = ph * PxMath.TAU;
            float y = -HOVER - 2f * (float)Math.Sin(ph * PxMath.TAU);
            // 受光时周围暖光鼓起
            float facing = Math.Abs((float)Math.Cos(th));
            p.Glow(0f, y, 20f, _c[4], 0.3f + 0.12f * facing);
            float flash = PxPickupLib.Coin3d(_layer, p, 0f, y, R, TH, th, _c);
            p.Glow(-1f, y - 1f, 12f, _c[6], 0.35f * flash);
            // 闪光离开币边时挑出一颗星芒
            if (flash > 0.3f)
                PxPickupLib.Glint(p, -4f, y - 4f, 1f + 3.2f * flash, _c[6], 0.5f * flash);
            // 周围小高光一明一暗地轮着闪
            for (int i = 0; i < 5; i++)
            {
                const float life = 0.35f;
                float age = (((t - (i / 5f) * T - PxMath.Rand(i, _seed, 3) * 0.08f) % T) + T) % T;
                if (age > life) continue;
                float a = PxMath.Rand(i, _seed, 1) * PxMath.TAU + i * 2.1f;
                float d = 10f + PxMath.Rand(i, _seed, 2) * 5f;
                float k = (float)Math.Sin((age / life) * Math.PI);
                PxPickupLib.Glint(p, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.85f - age * 8f,
                    (float)Math.Round(2f * k), i % 2 != 0 ? _c[6] : PxColor.White, 0.35f * k);
            }
        }

        private float _t;

        private float LoopT()
        {
            // 循环类：绘制时按周期取相位，避免接缝
            return _t % Meta.Duration;
        }
    }
}
