using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·直碾（px-tech-chimang_zhinian）：白亮的巨物横过田野，只沿一个方向直线碾出，
    /// 麦子还没碰着，被碾过的地面先焦了一片。
    /// 自绘重做（炽白红 8 阶，204×136 / 2.0s / 30fps / 贴地）。
    /// 分镜：白亮炽蟒身自左沿直线横碾到右（整段有位移，横跨大半画宽，0.05–1.30s）→ 蟒身前方地面先焦：
    /// 锯齿裂纹与焦斑随蟒头推进逐段点亮，身后尾随连续短火舌、火星与热浪带 → 尾段地面留一条长焦痕与余烬，
    /// 一直拖到最后一帧。白亮感用亮芯（C6/C7）叠暗红边。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechChimangZhinian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_zhinian", "炽蟒·直碾", 204, 136, 102, 112, 2f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#350F05");
        private static readonly uint C2 = PxColor.Hex("#531405");
        private static readonly uint C3 = PxColor.Hex("#922407");
        private static readonly uint C4 = PxColor.Hex("#D03308");
        private static readonly uint C5 = PxColor.Hex("#FF3806");
        private static readonly uint C6 = PxColor.Hex("#FFA37B");
        private static readonly uint C7 = PxColor.Hex("#FFD3BE");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFD3BE"), PxColor.Hex("#FF8C33"), PxColor.Hex("#FF3806"), PxColor.Hex("#DA350A") };

        private static readonly PxTechFamKit.Ramp BodyRamp = new PxTechFamKit.Ramp(
            C1, C3, C4, C5, C7);

        private const float Move0 = 0.05f, Move1 = 1.30f;
        private const float BodyLen = 62f;
        private const float Done0 = 1.45f, Done1 = 2.02f;
        private readonly int _seed = 6765;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float MoveU { get { return PxMath.OutCubic(PxMath.Seg(_t, Move0, Move1)); } }
        /// <summary>蟒身可见度：碾出后渐隐。</summary>
        private float SnakeK { get { return 1f - PxMath.Smooth(1.35f, 1.80f, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(Done0, Done1, _t); } }
        /// <summary>地面焦痕余温：留到最后一帧。</summary>
        private float ScorchK { get { return 1f - PxMath.Smooth(1.50f, 2.08f, _t); } }

        private float HeadX { get { return -78f + 156f * MoveU; } }
        /// <summary>身后可见身长：起手只有头，随后身子一段段拖出。</summary>
        private float BodyL { get { return BodyLen * PxMath.Seg(_t, 0.05f, 0.38f); } }

        private void BodyPath(float s, out float x, out float y)
        {
            x = HeadX - BodyL * (1f - s);
            y = -18f + 3f * (float)Math.Sin(s * Math.PI * 1.4f + _t * 1.6f);
        }

        // ======================= 背层：贴地焦痕 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float sk = ScorchK * Settle;
            if (sk <= 0.03f) return;
            // 碾过处长焦痕：自起点一路铺到当前蟒头后
            float x0 = -78f, x1 = Math.Min(HeadX - 6f, 78f);
            if (x1 > x0)
            {
                float w = x1 - x0;
                { float _ea = sk; if (_ea > 0.18f) p.Ellipse((x0 + x1) * 0.5f, 1f, w * 0.5f, 5.0f, C1, 1f); }
                { float _ea = sk; if (_ea > 0.18f) p.Ellipse((x0 + x1) * 0.5f, 0.6f, w * 0.42f, 3.0f, C2, 1f); }
            }
            // 沿焦痕排布的余热炭斑（随推进逐段点亮）
            for (int i = 0; i < 5; i++)
            {
                float u = (i + 0.5f) / 5f;
                float px = -74f + 148f * u;
                if (px > HeadX - 4f) break;
                PxCharBrush.Patch(p, px, 1f, 11f, 3.0f, _seed + 7 + i, C1, C2, C4, 0.55f * sk);
            }
            // 蟒头脚下热浪光
            p.Glow(HeadX, -8f, 26f, C4, 0.16f * SnakeK * Settle);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            float sk = SnakeK * settle;

            if (sk > 0.30f)
            {
                DrawBody(p, sk, t);
                DrawHead(p, sk, t);
                DrawTrailFlames(p, sk, t);
                DrawCracks(p, sk);
            }
            DrawSparks(p, t, sk);
            DrawEmbers(p, ScorchK * settle, t);
        }

        /// <summary>蟒身：粗重直线蛇身，暗描边 → 红身 → 腹暗 → 脊亮，脊上节环。</summary>
        private void DrawBody(PxPainter p, float k, float t)
        {
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                BodyPath(s, out x, out y);
            }, 0f, 1f, 5.4f, 10.6f, BodyRamp, k, 0.5f, 7f, 0f, 6);
        }

        /// <summary>蟒头：白亮实心头芯叠暗红边 + 头顶焰冠 + 前缘一排亮点。</summary>
        private void DrawHead(PxPainter p, float k, float t)
        {
            BodyPath(1f, out float hx, out float hy);
            p.Circle(hx, hy, 10.2f, C1, 1f);
            p.Circle(hx, hy, 8.6f, C4, 1f);
            p.Circle(hx - 1.5f, hy - 1f, 5.6f, C5, 1f);
            p.Circle(hx - 2.2f, hy - 1.4f, 2.8f, C7, 1f);
            // 头顶焰冠
            float h = (30f + 4f * (float)Math.Sin(t * 9f)) * k;
            if (h > 3f)
                PxTechFamKit.SolidFlame(p, hx - 2f, hy - 4f, h, 8.0f, 2.5f, 1.4f, t, _seed + 20, C3, C5, C7, k);
            // 前缘白亮点
            for (int i = -2; i <= 2; i++)
            {
                p.Dot(hx + 6.5f, hy + i * 3.2f, i == 0 ? C7 : C6, 1f);
            }
            p.Glow(hx, hy, 16f, C5, 0.22f * k);
        }

        /// <summary>身后尾随的连续短火舌：沿蟒身后半排开，略向后倒。</summary>
        private void DrawTrailFlames(PxPainter p, float k, float t)
        {
            for (int i = 0; i < 3; i++)
            {
                float s = 0.35f + 0.50f * i / 2f;
                BodyPath(s, out float x, out float y);
                float h = (9f + 3f * PxStick.H(_seed, i, 5)) * k;
                if (h < 3f) continue;
                PxTechFamKit.SolidFlame(p, x, y - 2f, h, 5.5f, -2.2f, 1.0f, t + i * 0.12f,
                    _seed + 30 + i, C3, C5, C6, k);
            }
        }

        /// <summary>蟒头前方先焦的锯齿地裂：三条随推进点亮，头过之后留痕。</summary>
        private void DrawCracks(PxPainter p, float k)
        {
            if (k < 0.30f) return;
            BodyPath(1f, out float hx, out float hy);
            for (int c = 0; c < 3; c++)
            {
                float ang = (c - 1) * 0.26f;
                float len = 15f + 5f * PxStick.H(_seed + c, 2, 1);
                PxTechFamKit.Crack(p, hx - 2f, 1f, ang, len, _seed + 31 + c, C1, C4, C6, 1f,
                    PxMath.Seg(k, 0.30f, 0.80f));
            }
        }

        /// <summary>碾出的火星：朝推进方向两侧溅开。</summary>
        private void DrawSparks(PxPainter p, float t, float k)
        {
            if (k < 0.20f) return;
            BodyPath(1f, out float hx, out float hy);
            PxStick.Sparks(p, hx, hy - 2f, t, Move0, 0.85f, 8, -0.6f, 0.6f, 12f, 26f, 100f,
                _seed + 50, Spark, 1f, 1.5f, 0f);
        }

        /// <summary>尾段焦痕余红明灭 + 上浮烬屑。</summary>
        private void DrawEmbers(PxPainter p, float k, float t)
        {
            // 贴地余烬点：只随焦痕余温走，留到最后一帧
            if (ScorchK > 0.03f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float cyc = PxMath.Fract(t * 1.2f + i * 0.23f);
                    float ex = -74f + 148f * PxStick.H(_seed, i, 21);
                    p.Dot(ex, 1f, cyc > 0.5f ? C4 : C3, 1f);
                    if (cyc > 0.6f) p.Dot(ex, 0f, C5, 1f);
                }
            }
            if (k < 0.02f) return;
            for (int i = 0; i < 6; i++)
            {
                float life = 0.9f + 0.4f * PxStick.H(_seed, i, 31);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 32));
                float ex = -70f + 140f * PxStick.H(_seed, i, 33);
                PxEmberBrush.Ember(p, ex, -4f - 34f * cyc, (1f - cyc) * k, 1.5f, Spark, 0.3f);
            }
        }
    }
}
