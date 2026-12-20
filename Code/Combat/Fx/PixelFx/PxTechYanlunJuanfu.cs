using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰轮·卷辐（tq_yanlun_juanfu）：sprite_034「焰轮」的控制技。
    /// 母题 Chain#4；长鞭似的火辐甩出缠上四肢，把人拴在轮边随轮转半圈。
    /// </summary>
    public sealed class PxTechYanlunJuanfu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_juanfu", "焰轮·卷辐", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 4, 5618,
            228f, 150f, 114f, 124f, 2.2f,
            0.38f, 49.362f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDFBF"), PxColor.Hex("#FFBB7E"), PxColor.Hex("#FF720C"), PxColor.Hex("#D0590C"), PxColor.Hex("#923B0A"), PxColor.Hex("#532107"), PxColor.Hex("#351606"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDFBF"), PxColor.Hex("#FFA936"), PxColor.Hex("#FF720C"), PxColor.Hex("#DA520D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
