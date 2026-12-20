using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烽烟·直烟（tq_fengyan_shen）：sprite_075「烽烟」的特征技。
    /// 母题 Wall#2；一道浓烟压得笔直翻上高处，四野皆可望见，烟里的人却喘不匀、睁不开眼。
    /// </summary>
    public sealed class PxTechFengyanShen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengyan_shen", "烽烟·直烟", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 2, 2923,
            180f, 124f, 90f, 102f, 2.8f,
            0.4f, 48f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#ECE2D0"), PxColor.Hex("#D7C2A1"), PxColor.Hex("#A08260"), PxColor.Hex("#916343"), PxColor.Hex("#6C412B"), PxColor.Hex("#3E2419"), PxColor.Hex("#2A1810"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#ECE2D0"), PxColor.Hex("#D0B160"), PxColor.Hex("#A08260"), PxColor.Hex("#AA5A37") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
