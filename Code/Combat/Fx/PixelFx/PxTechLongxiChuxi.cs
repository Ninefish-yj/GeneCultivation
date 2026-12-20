using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·初息（tq_longxi_chuxi）：sprite_119「龙息」的普攻起手。
    /// 母题 Beam#1；胸前凝出一口灼热长息，俯身先吐出一小股锥形热汽，前面数步的空气被烘得弯了一下。
    /// </summary>
    public sealed class PxTechLongxiChuxi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_chuxi", "龙息·初息", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 1, 8675,
            228f, 150f, 114f, 124f, 1.8f,
            0.36f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDBC0"), PxColor.Hex("#FFB380"), PxColor.Hex("#FF5E12"), PxColor.Hex("#D04C10"), PxColor.Hex("#92330C"), PxColor.Hex("#531C08"), PxColor.Hex("#351307"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBC0"), PxColor.Hex("#FF9F39"), PxColor.Hex("#FF5E12"), PxColor.Hex("#DA4810") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
