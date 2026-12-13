using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 宝石旋转（上游 pickups/gem-spin）：一颗明亮式切工的红宝石绕轴翻转——各个切面轮流吃光，
    /// 闪光在冠面滚过，折射光在地面上滑动，周围星芒一明一暗地眨眼。64×64、原点 (32,56)、
    /// 时长 2.4s 循环、地面背景。
    /// 悬浮、地面阴影与星芒高光改编自 Sprite Fusion 的开源拾取物与闪光
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGemSpin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("gem-spin", "宝石旋转", 64, 64, 32, 56, 2.4f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(32, 32);
        private readonly PxPickupLib.GemSolid _gem;
        private const float HOVER = 19f;
        private float _t;

        public PxGemSpin(uint[] palette = null, int seed = 6)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#16040e"), PxColor.Hex("#3e0a1e"), PxColor.Hex("#760e2e"), PxColor.Hex("#b8163c"),
                PxColor.Hex("#ec3250"), PxColor.Hex("#ff7482"), PxColor.Hex("#ffc4c8"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
            _gem = PxPickupLib.Brilliant(7.5f, 3.2f, 0.5f, 9.5f, 0.9f, 8);
        }

        public void Update(float dt) { _t += dt; }

        private void Pose(float t, out float y, out float spin)
        {
            float T = Meta.Duration;
            y = -HOVER - 1.8f * (float)Math.Sin((t / T) * PxMath.TAU);
            spin = (t / T) * (float)Math.PI;
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            Pose(t, out float y, out float spin);
            float lift = (-y - HOVER + 2f) / 4f;
            PxPickupLib.BlobShadow(p, 0f, 8f - lift * 1.5f, 0.75f - lift * 0.2f);
            // 透石的折射光随翻转在地面上滑
            for (int k = 0; k < 3; k++)
            {
                float a = spin * 4f + (k * PxMath.TAU) / 3f;
                float x = (float)Math.Sin(a) * 9f;
                float k2 = 0.5f + 0.5f * (float)Math.Cos(a);
                if (k2 < 0.15f) continue;
                p.Dot(x, 0f, k2 > 0.7f ? _c[6] : _c[5], k2 * 1.2f);
                p.Dot(x + 1f, 0f, _c[4], k2 * 0.8f);
                p.Dot(x - 1f, 0f, _c[4], k2 * 0.6f);
                p.Glow(x + 0.5f, 0f, 6f, _c[5], 0.3f * k2);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            Pose(t, out float y, out float spin);
            // 一圈宽软光晕 + 一颗热核
            p.GlowRing(0f, y - 1f, 5f, 15f, _c[4], 0.34f);
            p.Glow(0f, y, 26f, _c[3], 0.14f);
            PxPickupLib.DrawGem(_layer, p, _gem, 0f, y, spin, _c, new PxPickupLib.GemDrawOpts { Tilt = 0.22f });
            // 切面正对光时挑出一颗星芒，一个循环两次
            float f = (spin * 4f / PxMath.TAU) % 1f;
            float fk = Math.Max(0f, 1f - Math.Abs(f - 0.5f) / 0.08f);
            if (fk > 0f)
                PxPickupLib.Glint(p, -3f, y - 3f, 3.4f * PxMath.OutQuad(fk), _c[6], 0.45f * fk);
            // 周围星芒轮着闪
            for (int i = 0; i < 8; i++)
            {
                const float life = 0.4f;
                float age = (((t - (i / 8f) * Meta.Duration - PxMath.Rand(i, _seed, 3) * 0.1f) % Meta.Duration) + Meta.Duration) % Meta.Duration;
                if (age > life) continue;
                float a = PxMath.Rand(i, _seed, 1) * PxMath.TAU + i * 2.4f;
                float d = 10f + PxMath.Rand(i, _seed, 2) * 7f;
                float k = (float)Math.Sin((age / life) * Math.PI);
                PxPickupLib.Glint(p, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.8f - age * 6f,
                    (float)Math.Round(2.4f * k * (0.6f + 0.4f * PxMath.Rand(i, 9))),
                    i % 3 != 0 ? _c[6] : PxColor.White, 0.4f * k);
            }
        }
    }
}
