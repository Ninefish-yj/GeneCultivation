using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶火·点红（tq_zaohuo_dianhong）：sprite_046「灶火」的普攻起手。
    /// 母题 Projectile#0；灶膛一点红轻轻弹起，燎过锅底，留下一星安分的暖烫。
    /// </summary>
    public sealed class PxTechZaohuoDianhong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zaohuo_dianhong", "灶火·点红", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 7048,
            180f, 124f, 90f, 102f, 1.6f,
            0.36f, 42f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F7E4CC"), PxColor.Hex("#EFC598"), PxColor.Hex("#D98A4A"), PxColor.Hex("#B76935"), PxColor.Hex("#834422"), PxColor.Hex("#4A2614"), PxColor.Hex("#31180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E4CC"), PxColor.Hex("#ECB555"), PxColor.Hex("#D98A4A"), PxColor.Hex("#C65E2C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
