using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 振羽·斜步（tq_zhenyu_xiebux）：sprite_112「振羽」的身法技。
    /// 母题 Dash#1；顺着振羽的风势斜滑出半步，衣袍被热风带起，人在步间换了个位置，追来的锋芒落了空。
    /// </summary>
    public sealed class PxTechZhenyuXiebux : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhenyu_xiebux", "振羽·斜步", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 1, 7836,
            228f, 150f, 114f, 124f, 1.7f,
            0.32f, 44f, 0.5f, 12f, 5,
            new uint[] { PxColor.Hex("#FFEAC9"), PxColor.Hex("#FFD393"), PxColor.Hex("#FFAC3E"), PxColor.Hex("#D07F2D"), PxColor.Hex("#92521E"), PxColor.Hex("#532E12"), PxColor.Hex("#351D0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEAC9"), PxColor.Hex("#FFC64F"), PxColor.Hex("#FFAC3E"), PxColor.Hex("#DA6F26") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
