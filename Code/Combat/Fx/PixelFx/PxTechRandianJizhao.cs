using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃点·即着（tq_randian_jizhao）：sprite_032「燃点」的特征技。
    /// 母题 Burst#1；话音未落，身周热浪爆开，光声同起，没想烫谁，只是全点到了燃点。
    /// </summary>
    public sealed class PxTechRandianJizhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-randian_jizhao", "燃点·即着", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 5238,
            228f, 150f, 114f, 124f, 2.2f,
            0.38f, 48f, 0.7f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE6C2"), PxColor.Hex("#FFC983"), PxColor.Hex("#FF9418"), PxColor.Hex("#D06F14"), PxColor.Hex("#92480E"), PxColor.Hex("#532809"), PxColor.Hex("#351A07"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6C2"), PxColor.Hex("#FFBA3C"), PxColor.Hex("#FF9418"), PxColor.Hex("#DA6313") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
