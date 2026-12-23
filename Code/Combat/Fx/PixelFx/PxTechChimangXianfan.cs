using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·掀翻（tq_chimang_xianfan）：Hex 控制技。
    /// 热浪在脚边翻成一片涡，近旁的人被掀得脚步散乱，直勾勾站住也被热气逼得连退数步。
    /// 自绘重做（暗红橙 8 阶，204×136 / 2.6s / 30fps / 贴地）。
    /// 分镜：脚边翻起涡底环 → 四条粗火舌臂自涡心旋转外翻甩开（随时间旋转 + 外扩）
    /// → 两波掀翻脉冲（臂伸长、矮火焰外甩、火星迸出）→ 涡底暗下去，余烬收尾。
    /// 全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechChimangXianfan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_xianfan", "炽蟒·掀翻", 204, 136, 102, 112, 2.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#330D05");
        private static readonly uint C2 = PxColor.Hex("#4E1205");
        private static readonly uint C3 = PxColor.Hex("#892006");
        private static readonly uint C4 = PxColor.Hex("#C12C07");
        private static readonly uint C5 = PxColor.Hex("#E82E04");
        private static readonly uint C6 = PxColor.Hex("#F59F7A");
        private static readonly uint C7 = PxColor.Hex("#FAD1BE");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FAD1BE"), PxColor.Hex("#F48732"), PxColor.Hex("#E82E04"), PxColor.Hex("#CE3009") };

        private static readonly PxTechFamKit.Ramp Arm = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float Cx = 0f, Cy = -6f;
        private const float TGone0 = 2.05f, TGone1 = 2.52f;
        private readonly int _seed = 6858;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Settle { get { return 1f - PxMath.Smooth(TGone0, TGone1, _t); } }
        private float Wave1 { get { return PxStick.Pulse(_t, 0.55f, 0.14f, 0.20f, 0.24f); } }
        private float Wave2 { get { return PxStick.Pulse(_t, 1.45f, 0.14f, 0.20f, 0.24f); } }
        private float Ext { get { return 1f + 0.35f * (Wave1 + Wave2); } }

        private void ArmPath(int i, float u, out float x, out float y, float ext, float rot)
        {
            float baseAng = i * (float)Math.PI * 0.5f + (float)Math.PI * 0.25f;
            float ang = baseAng + rot * u;
            float r = (8f + 26f * u) * ext;
            x = Cx + r * (float)Math.Cos(ang);
            y = Cy + r * 0.55f * (float)Math.Sin(ang);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Settle;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 1f, 34f, 6f, C1, 1f); }
            PxTechFamKit.GroundBand(p, Cx, Cy + 1f, 36f, 11f, 0.70f, C1, C3, C4, 1f);
            p.Glow(Cx, Cy, 34f, C4, 0.18f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Settle;
            if (k <= 0.04f) return;
            float rot = t * 1.1f;
            float ext = Ext;

            // 四条粗火舌臂：自涡心旋转外翻甩开
            for (int i = 0; i < 4; i++)
            {
                PxTechFamKit.Serpent(p, (float u, out float x, out float y) => ArmPath(i, u, out x, out y, ext, rot),
                    0f, 1f, 5.2f, 1.6f, Arm, k, 0f, 7f, i * 1.3f, 9);

                // 臂尖火舌
                float tx, ty; ArmPath(i, 1f, out tx, out ty, ext, rot);
                float h = (11f + 4f * (float)Math.Sin(t * 8f + i * 1.9f)) * k;
                if (h > 2.5f)
                    PxTechFamKit.SolidFlame(p, tx, ty, h, 6.5f, 3f * (float)Math.Cos(rot), 1.2f, t + i * 0.11f,
                        _seed + 20 + i, C3, C5, C6, 1f);
            }

            // 涡底一圈矮火焰
            for (int i = 0; i < 8; i++)
            {
                float an = i * (float)Math.PI / 4f;
                float fx = Cx + 26f * (float)Math.Cos(an);
                float fy = Cy + 8f * (float)Math.Sin(an);
                float h = (6f + 3f * (float)Math.Sin(t * 9f + i * 1.5f)) * k;
                PxTechFamKit.SolidFlame(p, fx, fy, h, 5f, 1.6f * (float)Math.Sin(an), 1f, t + i * 0.1f,
                    _seed + 40 + i, C2, C4, C6, 1f);
            }

            // 掀翻脉冲：向外甩火星
            PxStick.Sparks(p, Cx, Cy - 2f, t, 0.55f, 0.55f, 12, 0f, PxMath.TAU, 34f, 96f, 60f, _seed + 60, Spark, 0.8f, 1.4f, 0f);
            PxStick.Sparks(p, Cx, Cy - 2f, t, 1.45f, 0.55f, 12, 0f, PxMath.TAU, 34f, 96f, 60f, _seed + 61, Spark, 0.8f, 1.4f, 0f);

            // 收尾：余烬上浮
            if (k < 0.95f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float cyc = PxMath.Fract(t * 0.85f + i * 0.21f);
                    float ex = Cx - 26f + 52f * PxStick.H(_seed, i, 5);
                    float ey = Cy - 4f - 40f * cyc;
                    PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.4f, Spark, 0.3f);
                }
            }
        }
    }
}
