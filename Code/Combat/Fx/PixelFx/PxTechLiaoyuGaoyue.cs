using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎宇·高跃（tq_liaoyu_gaoyue）：sprite_128「燎宇」的身法技。
    /// 母题 Dash#4；身形借火势拔起，顺着向上的焰势掠到高处，落地时脚下余热还未散尽。
    /// </summary>
    public sealed class PxTechLiaoyuGaoyue : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoyu_gaoyue", "燎宇·高跃", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 4, 1943,
            252f, 166f, 126f, 138f, 1.6f,
            0.34f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF0D2"), PxColor.Hex("#FFDFA4"), PxColor.Hex("#FFC868"), PxColor.Hex("#D09249"), PxColor.Hex("#925D2E"), PxColor.Hex("#53341B"), PxColor.Hex("#352011"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF0D2"), PxColor.Hex("#FFD464"), PxColor.Hex("#FFC868"), PxColor.Hex("#DA7D3B") },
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
