using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烛泪·粘着（tq_zhulei_zhanjiao）：sprite_047「烛泪」的特征技。
    /// 母题 Mark#0；蜡泪粘着衣角甩不脱，越甩越烫，缠着人迟迟不肯落下。
    /// </summary>
    public sealed class PxTechZhuleiZhanjiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhulei_zhanjiao", "烛泪·粘着", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 0, 7289,
            180f, 124f, 90f, 102f, 2.2f,
            0.42f, 42f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FCF0D6"), PxColor.Hex("#F9DFAE"), PxColor.Hex("#F0C880"), PxColor.Hex("#C69259"), PxColor.Hex("#8C5D38"), PxColor.Hex("#4F3420"), PxColor.Hex("#342014"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCF0D6"), PxColor.Hex("#F8D470"), PxColor.Hex("#F0C880"), PxColor.Hex("#D27D47") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
