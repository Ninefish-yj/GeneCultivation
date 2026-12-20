using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎轮·护轮（tq_yanlun_hulun）：sprite_130「炎轮」的护体技。
    /// 母题 Shield#3；赤轮转到手外，旋环屏障贴着身周缓缓护持，轮焰替人挡下迎面来的火与锋。
    /// </summary>
    public sealed class PxTechYanlunHulun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_hulun", "炎轮·护轮", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 3, 2182,
            252f, 166f, 126f, 138f, 2.4f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEBD0"), PxColor.Hex("#FFD5A1"), PxColor.Hex("#FFB060"), PxColor.Hex("#D08243"), PxColor.Hex("#92542B"), PxColor.Hex("#532F19"), PxColor.Hex("#351D10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD0"), PxColor.Hex("#FFC860"), PxColor.Hex("#FFB060"), PxColor.Hex("#DA7137") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
