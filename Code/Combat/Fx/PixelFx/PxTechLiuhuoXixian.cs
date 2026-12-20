using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流火·走线（tq_liuhuo_xixian）：sprite_017「流火」的普攻起手。
    /// 母题 Beam#0；把熔滴拉成一线贴甲缝游走，一线赤光走过，护具先软，血肉后焦，走出来时甲还站着。
    /// </summary>
    public sealed class PxTechLiuhuoXixian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liuhuo_xixian", "流火·走线", 204, 136, 102, 112, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 3285,
            204f, 136f, 102f, 112f, 1.7f,
            0.38f, 38f, 0.35f, 0f, 4,
            new uint[] { PxColor.Hex("#FFD7C0"), PxColor.Hex("#FFAA7F"), PxColor.Hex("#FF4A10"), PxColor.Hex("#D03E0F"), PxColor.Hex("#922B0B"), PxColor.Hex("#531807"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7C0"), PxColor.Hex("#FF9538"), PxColor.Hex("#FF4A10"), PxColor.Hex("#DA3E0F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
