using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烽烟·起烟（tq_fengyan_chong）：sprite_075「烽烟」的普攻起手。
    /// 母题 Burst#1；湿柴点起，一股黑烟直直升上半空，近处的人被熏得眯起了眼。
    /// </summary>
    public sealed class PxTechFengyanChong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengyan_chong", "烽烟·起烟", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 2870,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#ECE2D0"), PxColor.Hex("#D7C2A1"), PxColor.Hex("#A08260"), PxColor.Hex("#916343"), PxColor.Hex("#6C412B"), PxColor.Hex("#3E2419"), PxColor.Hex("#2A1810"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#ECE2D0"), PxColor.Hex("#D0B160"), PxColor.Hex("#A08260"), PxColor.Hex("#AA5A37") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
