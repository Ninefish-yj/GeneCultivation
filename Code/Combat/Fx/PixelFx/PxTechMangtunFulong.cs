using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·腹笼（tq_mangtun_fulong）：sprite_106「蟒吞」·「整片地界被吞进腹里，四周火墙收拢成笼，热在里头闷着不散，被困的人只觉得呼吸发烫」。
    /// 自绘重做（暗红橙 8 阶，204×136 / 3.2s / 30fps / 贴地）。
    /// 分镜：一圈高火舌沿椭圆拔起成腹笼火墙（0–0.45s，内圈再垫一道矮亮焰）→ 四道向内弯的粗焰肋拱成腹腔穹顶
    /// （顶部交错，像肋骨笼）→ 笼底暗红发亮，火星打转、热雾团闷在里头缓缓上浮 → 整笼两段慢慢收拢（rx 62→54→46）
    /// → 尾段火舌缩矮散焰。全程实心绘制，不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechMangtunFulong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_fulong", "蟒吞·腹笼", 204, 136, 102, 112, 3.2f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#350E05");
        private static readonly uint C2 = PxColor.Hex("#531405");
        private static readonly uint C3 = PxColor.Hex("#922307");
        private static readonly uint C4 = PxColor.Hex("#D03108");
        private static readonly uint C5 = PxColor.Hex("#FF3606");
        private static readonly uint C6 = PxColor.Hex("#FFA27B");
        private static readonly uint C7 = PxColor.Hex("#FFD3BE");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFD3BE"), PxColor.Hex("#FF8B33"), PxColor.Hex("#FF3606"), PxColor.Hex("#DA340A")
        };

        private static readonly PxTechFamKit.Ramp CageRamp = new PxTechFamKit.Ramp(
            C2, C3, C4, C5, C6);

        private const int WallN = 16;
        private readonly int _seed = 7015;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Rise { get { return PxMath.Smooth(0f, 0.45f, _t); } }
        /// <summary>笼径两段收拢：62→54→46，之后保持。</summary>
        private float Rx { get { return PxStick.Key(_t, new[] { 0f, 62f, 1.30f, 54f, 1.90f, 46f, 2.60f, 46f }); } }
        private float Settle { get { return 1f - PxMath.Smooth(2.60f, 3.23f, _t); } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f || Settle <= 0.01f) return;
            float rx = Rx;
            p.Ellipse(0f, 1f, rx * 0.90f, 9f, C1, 1f);
            PxTechFamKit.GroundBand(p, 0f, 0f, rx * 0.92f, 10f, 0.70f, C2, C3, C4, 1f);
            p.Glow(0f, -6f, 30f, C4, 0.22f * Settle);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle > 0.01f)
            {
                DrawWall(p, t);
                DrawRibs(p, t);
            }
            DrawMist(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>腹笼火墙：16 根高火舌沿椭圆一圈 + 内圈矮亮焰垫底。</summary>
        private void DrawWall(PxPainter p, float t)
        {
            float rx = Rx, ry = 18f;
            float rise = Rise * Settle;
            for (int i = 0; i < WallN; i++)
            {
                float ang = PxMath.TAU * i / WallN;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float ex = cs * rx, ey = sn * ry;
                float h = (30f + 12f * PxStick.H(_seed, i, 3)) * rise;
                if (h < 3f) continue;
                float w = 9f + 2f * PxStick.H(_seed, i, 5);
                float lean = cs * 4f;
                PxTechFamKit.SolidFlame(p, ex, ey, h, w, lean, 1.6f, t + i * 0.13f,
                    _seed + 20 + i * 5, C3, C5, C6, 1f);
                PxTechFamKit.SolidFlame(p, ex + 0.8f, ey, h * 0.70f, w * 0.55f, lean, 1.2f,
                    t + i * 0.17f, _seed + 60 + i * 5, C4, C5, C7, 1f);
            }
            // 内圈矮亮焰
            for (int i = 0; i < 12; i++)
            {
                float ang = PxMath.TAU * i / 12f + 0.13f;
                float ex = (float)Math.Cos(ang) * rx * 0.80f;
                float ey = (float)Math.Sin(ang) * ry * 0.72f;
                float h = 13f * rise * (0.8f + 0.3f * PxStick.H(_seed, i, 7));
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, ex, ey, h, 5.5f, 0f, 1f, t + i * 0.15f,
                    _seed + 100 + i * 5, C4, C5, C7, 1f);
            }
        }

        /// <summary>四道向内弯的粗焰肋：拱成腹腔肋骨笼，顶部交错。</summary>
        private void DrawRibs(PxPainter p, float t)
        {
            float[] arch = { 18f, 27f, 35f, 42f };
            for (int k = 0; k < arch.Length; k++)
            {
                float a = arch[k] * Settle;
                if (a < 3f) continue;
                float xOff = (k - 1.5f) * 5f;
                int kk = k;
                PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
                {
                    x = -50f + xOff + 100f * s;
                    y = -a * (float)Math.Sin(Math.PI * s) + xOff * 0.2f;
                }, 0f, 1f, 5.5f, 4.5f, CageRamp, 1f, 1.2f, 9f, 0f, 2);
            }
        }

        /// <summary>闷在笼内的热雾团：实心小圆叠成不规则粗团，缓缓上浮。</summary>
        private void DrawMist(PxPainter p, float t)
        {
            for (int i = 0; i < 4; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 31);
                float cyc = PxMath.Fract(t * 0.70f / life + PxStick.H(_seed, i, 32));
                float bx = -26f + 52f * PxStick.H(_seed, i, 33);
                float y = -8f - 30f * cyc;
                uint col = cyc < 0.5f ? C2 : C3;
                p.Dot(bx, y, col, 1f);
                p.Dot(bx + 2f, y + 3f, col, 1f);
                p.Dot(bx - 2f, y + 3f, C2, 1f);
                p.Dot(bx + 1f, y - 2f, C3, 1f);
            }
        }

        /// <summary>笼内打转的火星 + 上浮烬屑。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            float rx = Rx, ry = 18f;
            for (int i = 0; i < 8; i++)
            {
                float ang = PxMath.TAU * i / 8f + t * 0.8f;
                float x = (float)Math.Cos(ang) * rx * 0.72f;
                float y = (float)Math.Sin(ang) * ry * 0.72f - 10f - 14f * PxMath.Fract(t * 0.6f + i / 8f);
                PxEmberBrush.Ember(p, x, y, Settle, 1.5f, Spark, 0.3f);
            }
            PxStick.Sparks(p, 0f, -4f, t, 0.45f, 0.70f, 10, 0f, PxMath.TAU, 20f, 50f, -14f,
                _seed + 11, Spark, 1f, 1f, 0f);
        }
    }
}
