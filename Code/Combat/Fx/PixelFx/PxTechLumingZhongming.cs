using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉鸣·钟鸣（tq_luming_zhongming）：sprite_043「炉鸣」的特征技。
    /// 母题 Roar#1；炉心一声轰鸣如敲巨钟，方圆之人胸口一闷，气力先被抽走。
    /// </summary>
    public sealed class PxTechLumingZhongming : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luming_zhongming", "炉鸣·钟鸣", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 1, 6700,
            252f, 166f, 126f, 138f, 3f,
            0.42f, 58f, 0.9f, 0f, 8,
            new uint[] { PxColor.Hex("#FFEBD1"), PxColor.Hex("#FFC98E"), PxColor.Hex("#FF7E0E"), PxColor.Hex("#D0610D"), PxColor.Hex("#92400A"), PxColor.Hex("#532407"), PxColor.Hex("#351706"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD1"), PxColor.Hex("#FFAF37"), PxColor.Hex("#FF7E0E"), PxColor.Hex("#DA580E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
