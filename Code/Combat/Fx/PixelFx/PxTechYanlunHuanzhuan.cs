using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎轮·环转（tq_yanlun_huanzhuan）：sprite_130「炎轮」的特征技。
    /// 母题 Field#0；焰河在身周盘成一轮赤环缓缓转动，每转一圈热便涨一层，环内寒邪灼散，靠近者自退。
    /// </summary>
    public sealed class PxTechYanlunHuanzhuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_huanzhuan", "炎轮·环转", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 2148,
            252f, 166f, 126f, 138f, 2.6f,
            0.34f, 58f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE7C9"), PxColor.Hex("#FFCC92"), PxColor.Hex("#FF9A3C"), PxColor.Hex("#D0732C"), PxColor.Hex("#924B1D"), PxColor.Hex("#532A11"), PxColor.Hex("#351A0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C9"), PxColor.Hex("#FFBD4E"), PxColor.Hex("#FF9A3C"), PxColor.Hex("#DA6625") },
            2, false);

        private float _t;

        public void Update(float dt) { _t += dt; _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 收尾贴地残火：母题尾段淡出后，末段补一层暗阶余烬，避免尾帧全空
            if (_t < Meta.Duration - 0.28f) return;
            p.Ellipse(0f, 1.6f, 10f, 2.2f, _fx.Pal[5], 1f);
            p.Ellipse(-3f, 1.2f, 4.5f, 1.4f, _fx.Pal[6], 1f);
            p.Ellipse(4f, 1.4f, 4f, 1.3f, _fx.Pal[6], 1f);
            p.Dot(-6f, -1.6f, _fx.Spark[2], 1f);
            p.Dot(6f, -2.2f, _fx.Spark[2], 1f);
        }
    }
}
