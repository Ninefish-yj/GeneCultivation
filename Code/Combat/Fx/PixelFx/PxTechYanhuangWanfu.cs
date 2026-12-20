using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·万火俯首（tq_yanhuang_wanfu）：sprite_132「炎皇」的终结技。
    /// 母题 Corona#1；皇气铺开成一片御火之场，万火俯首，自身火气一时臻于极盛，场中再无火焰敢与之争高。
    /// </summary>
    public sealed class PxTechYanhuangWanfu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_wanfu", "炎皇·万火俯首", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 1, 2518,
            252f, 166f, 126f, 138f, 3f,
            0.42f, 57.018f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFFAEA"), PxColor.Hex("#FFF2D3"), PxColor.Hex("#FFF6D8"), PxColor.Hex("#D0B093"), PxColor.Hex("#92705B"), PxColor.Hex("#533E33"), PxColor.Hex("#35251E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFFAEA"), PxColor.Hex("#FFEB9C"), PxColor.Hex("#FFF6D8"), PxColor.Hex("#DA9473") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
