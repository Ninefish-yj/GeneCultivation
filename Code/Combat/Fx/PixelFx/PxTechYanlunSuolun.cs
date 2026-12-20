using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎轮·锁轮（tq_yanlun_suolun）：sprite_130「炎轮」的控制技。
    /// 母题 Cage#1；赤轮横在敌手身前，火柱钉住四边逃路，轮子缓缓压住，让人半步也挪不开。
    /// </summary>
    public sealed class PxTechYanlunSuolun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_suolun", "炎轮·锁轮", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 1, 2188,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 56f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFBE84"), PxColor.Hex("#FF7A1A"), PxColor.Hex("#D05E15"), PxColor.Hex("#923E0F"), PxColor.Hex("#53230A"), PxColor.Hex("#351708"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFAD3D"), PxColor.Hex("#FF7A1A"), PxColor.Hex("#DA5614") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
