using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天焚·Sky Burn（tq_tianfen）：sprite_007「焚天」的一次性天降火雨打击（大范围 AoE，不是持续留场领域）。
    /// 语义裁定见 <c>TechniqueDomainScope.NonFieldSemanticIds</c>：描述「火从裂缝里垂落成几道火雨，落地炸开成小片火面」，
    /// 落完即散，不是「展开并持续留场的一片领域」，故不进常驻纯领域场、不自动开域；保留一次性像素特效。
    /// 母题 Rain（variant 3）：天裂火雨自顶垂落，落地炸成小片火面，3.4s 演完。
    /// </summary>
    public sealed class PxTechTianfen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianfen", "天焚·Sky Burn", 288, 190, 144, 160, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 3, 1207,
            288f, 190f, 144f, 160f, 3.4f,
            0.30f, 86f, 0.64f, 0f, 9,
            new uint[] { PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFD86A"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FA6A16"), PxColor.Hex("#C63A10"), PxColor.Hex("#7A220D"), PxColor.Hex("#3E140B"), PxColor.Hex("#140604") },
            new uint[] { PxColor.Hex("#FFFDF0"), PxColor.Hex("#FFE472"), PxColor.Hex("#FF8A20"), PxColor.Hex("#DE4E12") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}