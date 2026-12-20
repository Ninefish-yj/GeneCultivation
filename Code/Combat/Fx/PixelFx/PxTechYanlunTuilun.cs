using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎轮·推轮（tq_yanlun_tuilun）：sprite_130「炎轮」的普攻起手。
    /// 母题 Wave#0；身后赤轮往前一推，滚出一道贴地热浪卷向敌手，轮转半圈，暑气先逼得对方退了半步。
    /// </summary>
    public sealed class PxTechYanlunTuilun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_tuilun", "炎轮·推轮", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 2031,
            252f, 166f, 126f, 138f, 1.8f,
            0.34f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFC58C"), PxColor.Hex("#FF8A2E"), PxColor.Hex("#D06922"), PxColor.Hex("#924417"), PxColor.Hex("#53260E"), PxColor.Hex("#35180A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFB547"), PxColor.Hex("#FF8A2E"), PxColor.Hex("#DA5E1E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
