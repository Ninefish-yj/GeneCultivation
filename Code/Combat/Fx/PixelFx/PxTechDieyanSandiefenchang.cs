using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 叠焰·三叠焚场（tq_dieyan_sandiefenchang）：sprite_027「叠焰」的终结技。
    /// 母题 Field#4；三层火叠着铺开成焚场，热度一层压一层，退出来时衣角都已卷起。
    /// </summary>
    public sealed class PxTechDieyanSandiefenchang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dieyan_sandiefenchang", "叠焰·三叠焚场", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 4716,
            228f, 150f, 114f, 124f, 3f,
            0.44f, 60f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFEBCE"), PxColor.Hex("#FFD59C"), PxColor.Hex("#FFB055"), PxColor.Hex("#D0823C"), PxColor.Hex("#925427"), PxColor.Hex("#532F17"), PxColor.Hex("#351D0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBCE"), PxColor.Hex("#FFC85A"), PxColor.Hex("#FFB055"), PxColor.Hex("#DA7132") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
