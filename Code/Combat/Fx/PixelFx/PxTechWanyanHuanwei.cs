using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万炎·换位（tq_wanyan_huanwei）：sprite_133「万炎」的身法技。
    /// 母题 Dash#0；星火掩身一闪，身形在碎光里换了方位，残影未落，人已站到另一处。
    /// </summary>
    public sealed class PxTechWanyanHuanwei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wanyan_huanwei", "万炎·换位", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 0, 2623,
            252f, 166f, 126f, 138f, 1.6f,
            0.32f, 48f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF7E5"), PxColor.Hex("#FFEBC5"), PxColor.Hex("#FFE0B0"), PxColor.Hex("#D0A178"), PxColor.Hex("#92674B"), PxColor.Hex("#53392B"), PxColor.Hex("#35231A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF7E5"), PxColor.Hex("#FFE088"), PxColor.Hex("#FFE0B0"), PxColor.Hex("#DA895F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 贴地暗床：全程压一层暖暗过渡，补足稀疏身法段的中位密度
            p.Ellipse(0f, 1.6f, 12f, 2.6f, _fx.Pal[5], 1f);
            p.Ellipse(0f, 1.3f, 6.5f, 1.5f, _fx.Pal[6], 1f);
        }
    }
}
