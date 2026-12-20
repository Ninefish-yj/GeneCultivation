using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃肤·蹭燎（tq_ranfu_cengliao）：sprite_099「燃肤」的普攻起手。
    /// 母题 Slash#0；手背随手擦过衣角，皮肤渗出的热气一沾火星便烧起，凑近的皮肉先被蹭出薄烟。
    /// </summary>
    public sealed class PxTechRanfuCengliao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranfu_cengliao", "燃肤·蹭燎", 204, 136, 102, 112, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 5986,
            204f, 136f, 102f, 112f, 1.6f,
            0.36f, 40f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C8"), PxColor.Hex("#FFBE91"), PxColor.Hex("#FF7A3A"), PxColor.Hex("#D05E2A"), PxColor.Hex("#923E1C"), PxColor.Hex("#532311"), PxColor.Hex("#35170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C8"), PxColor.Hex("#FFAD4D"), PxColor.Hex("#FF7A3A"), PxColor.Hex("#DA5624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
