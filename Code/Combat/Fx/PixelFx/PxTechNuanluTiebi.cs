using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暖炉·贴壁（tq_nuanlu_tiebi）：sprite_053「暖炉」的普攻起手。
    /// 母题 Shield#0；掌心贴在冷铁上渡过去一点体温，泡罩似的暖意在手边化开，先护住自己不僵。
    /// </summary>
    public sealed class PxTechNuanluTiebi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-nuanlu_tiebi", "暖炉·贴壁", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 8038,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 44f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F9E7CC"), PxColor.Hex("#F2CC99"), PxColor.Hex("#E09A4C"), PxColor.Hex("#BB7336"), PxColor.Hex("#864B23"), PxColor.Hex("#4C2A15"), PxColor.Hex("#321A0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E7CC"), PxColor.Hex("#F0BD56"), PxColor.Hex("#E09A4C"), PxColor.Hex("#CA662D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
