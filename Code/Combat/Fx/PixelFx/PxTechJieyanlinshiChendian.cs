using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·沉点（tq_jieyanlinshi_chendian）：sprite_125「劫炎临世」的控制技。
    /// 母题 Cage#3；光往一个点沉落，锁链柱般把敌手钉在原地，周遭一切都在向那点聚拢靠拢。
    /// </summary>
    public sealed class PxTechJieyanlinshiChendian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_chendian", "劫炎临世·沉点", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 3, 1459,
            252f, 166f, 126f, 138f, 2.6f,
            0.42f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FBE2D0"), PxColor.Hex("#F4AF89"), PxColor.Hex("#E03200"), PxColor.Hex("#BB2F04"), PxColor.Hex("#862105"), PxColor.Hex("#4C1304"), PxColor.Hex("#320E04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE2D0"), PxColor.Hex("#F08930"), PxColor.Hex("#E03200"), PxColor.Hex("#CA3207") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
