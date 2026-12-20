using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 星火·搓窜（tq_xinghuo_cuocuan）：sprite_061「星火」的普攻起手。
    /// 母题 Projectile#0；指腹一搓，一颗星火划着短弧落在干草里，慢慢亮、慢慢暗，点不亮多大的地方。
    /// </summary>
    public sealed class PxTechXinghuoCuocuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinghuo_cuocuan", "星火·搓窜", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 1032,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FCEBCC"), PxColor.Hex("#F8D499"), PxColor.Hex("#EFAE4E"), PxColor.Hex("#C58038"), PxColor.Hex("#8C5324"), PxColor.Hex("#4F2E15"), PxColor.Hex("#341D0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEBCC"), PxColor.Hex("#F7C757"), PxColor.Hex("#EFAE4E"), PxColor.Hex("#D2702E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
