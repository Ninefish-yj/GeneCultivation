using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·锁核（tq_chuyan_suohe）：sprite_127「初炎」的控制技。
    /// 母题 Mark#2；火核烙印般锁住敌手旧创，一碰便温烫，新皮未生之前那点金黄始终消不掉。
    /// </summary>
    public sealed class PxTechChuyanSuohe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_suohe", "初炎·锁核", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 1761,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FCEFD1"), PxColor.Hex("#FADDA3"), PxColor.Hex("#F2C266"), PxColor.Hex("#C78E47"), PxColor.Hex("#8D5B2E"), PxColor.Hex("#50321A"), PxColor.Hex("#341F11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEFD1"), PxColor.Hex("#F8D163"), PxColor.Hex("#F2C266"), PxColor.Hex("#D37A3A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
