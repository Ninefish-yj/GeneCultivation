using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤俯（tq_huofenglin_fengfu）：sprite_116「火凤临」的终结技。
    /// 母题 Corona#5；人形火光缓缓自半空俯压下来，如浴火之凤落向地面，热浪压得整片地皮发焦，落地时只余一片赤红。
    /// </summary>
    public sealed class PxTechHuofenglinFengfu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengfu", "火凤临·凤俯", 228, 150, 114, 124, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 5, 8402,
            228f, 150f, 114f, 124f, 3.4f,
            0.5f, 50.877f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE6D1"), PxColor.Hex("#FFBA8C"), PxColor.Hex("#FF5008"), PxColor.Hex("#D04209"), PxColor.Hex("#922D08"), PxColor.Hex("#531906"), PxColor.Hex("#351205"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6D1"), PxColor.Hex("#FF9834"), PxColor.Hex("#FF5008"), PxColor.Hex("#DA410B") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
