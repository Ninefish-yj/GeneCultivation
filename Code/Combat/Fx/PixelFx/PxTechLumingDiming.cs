using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉鸣·低鸣（tq_luming_diming）：sprite_043「炉鸣」的普攻起手。
    /// 母题 Roar#0；喉间滚出一声低鸣，近前震得胸口发闷，跟着一记近身热推。
    /// </summary>
    public sealed class PxTechLumingDiming : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luming_diming", "炉鸣·低鸣", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 0, 6712,
            252f, 166f, 126f, 138f, 1.8f,
            0.38f, 50f, 0.7f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEDD3"), PxColor.Hex("#FFCE92"), PxColor.Hex("#FF8C1A"), PxColor.Hex("#D06A15"), PxColor.Hex("#92450F"), PxColor.Hex("#53270A"), PxColor.Hex("#351908"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDD3"), PxColor.Hex("#FFB63D"), PxColor.Hex("#FF8C1A"), PxColor.Hex("#DA5F14") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
