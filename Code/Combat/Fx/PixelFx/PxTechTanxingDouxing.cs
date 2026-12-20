using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭星·抖星（tq_tanxing_douxing）：sprite_048「炭星」的普攻起手。
    /// 母题 Projectile#0；从袖口里抖出一粒炭星，划着短弧落向脚边，只炸得开一小撮眨眼下的火星。
    /// </summary>
    public sealed class PxTechTanxingDouxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanxing_douxing", "炭星·抖星", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 7339,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F7E1C8"), PxColor.Hex("#EEBF91"), PxColor.Hex("#D67B3A"), PxColor.Hex("#B55F2A"), PxColor.Hex("#823E1C"), PxColor.Hex("#4A2311"), PxColor.Hex("#31170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E1C8"), PxColor.Hex("#EAAE4D"), PxColor.Hex("#D67B3A"), PxColor.Hex("#C55624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
