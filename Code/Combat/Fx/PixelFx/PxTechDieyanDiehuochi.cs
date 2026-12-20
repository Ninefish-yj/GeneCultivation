using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 叠焰·叠层火池（tq_dieyan_diehuochi）：sprite_027「叠焰」的特征技。
    /// 母题 Field#1；火场就地压成一池，头一层烫皮，第二层灼肉，站得越久越难拔脚。
    /// </summary>
    public sealed class PxTechDieyanDiehuochi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dieyan_diehuochi", "叠焰·叠层火池", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 4642,
            228f, 150f, 114f, 124f, 2.6f,
            0.34f, 56f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE5C4"), PxColor.Hex("#FFC788"), PxColor.Hex("#FF8F24"), PxColor.Hex("#D06C1C"), PxColor.Hex("#924613"), PxColor.Hex("#53270C"), PxColor.Hex("#351909"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5C4"), PxColor.Hex("#FFB842"), PxColor.Hex("#FF8F24"), PxColor.Hex("#DA6019") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
