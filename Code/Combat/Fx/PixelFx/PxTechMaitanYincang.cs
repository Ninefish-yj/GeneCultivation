using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 埋炭·藏红（tq_maitan_yincang）：sprite_065「埋炭」的普攻起手。
    /// 母题 Burst#0；把一块红炭埋进灰里，地上先炸起一小撮暗红火头，面上看着冷，底下还留着红。
    /// </summary>
    public sealed class PxTechMaitanYincang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-maitan_yincang", "埋炭·藏红", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 1539,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 48f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#F4E0C8"), PxColor.Hex("#E8BE91"), PxColor.Hex("#C97A3A"), PxColor.Hex("#AC5E2A"), PxColor.Hex("#7D3E1C"), PxColor.Hex("#472311"), PxColor.Hex("#2F170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F4E0C8"), PxColor.Hex("#E4AD4D"), PxColor.Hex("#C97A3A"), PxColor.Hex("#BE5624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
