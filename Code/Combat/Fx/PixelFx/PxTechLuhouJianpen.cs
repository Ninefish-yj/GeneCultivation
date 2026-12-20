using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉喉·喷喉（tq_luhou_jianpen）：sprite_040「炉喉」的特征技。
    /// 母题 Beam#1；四方热气先往喉口倒灌，随即从喉间喷成一道锥形白亮热流。
    /// </summary>
    public sealed class PxTechLuhouJianpen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luhou_jianpen", "炉喉·喷喉", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 1, 6291,
            252f, 166f, 126f, 138f, 2.6f,
            0.42f, 56f, 0.7f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE8C9"), PxColor.Hex("#FFCE93"), PxColor.Hex("#FF9E3E"), PxColor.Hex("#D0762D"), PxColor.Hex("#924C1E"), PxColor.Hex("#532B12"), PxColor.Hex("#351B0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE8C9"), PxColor.Hex("#FFBF4F"), PxColor.Hex("#FF9E3E"), PxColor.Hex("#DA6826") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
