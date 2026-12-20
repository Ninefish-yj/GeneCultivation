using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃躯·卷风（tq_ranqu_juanfeng）：sprite_101「燃躯」的普攻起手。
    /// 母题 Wave#0；整副身架从里到外燃着，掠过之处卷出一阵焦热风，草皮贴着风先一步卷了起来。
    /// </summary>
    public sealed class PxTechRanquJuanfeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranqu_juanfeng", "燃躯·卷风", 204, 136, 102, 112, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 6271,
            204f, 136f, 102f, 112f, 1.9f,
            0.38f, 50f, 0.65f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD6C0"), PxColor.Hex("#FFA97F"), PxColor.Hex("#FF460E"), PxColor.Hex("#D03C0D"), PxColor.Hex("#92290A"), PxColor.Hex("#531707"), PxColor.Hex("#351006"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD6C0"), PxColor.Hex("#FF9337"), PxColor.Hex("#FF460E"), PxColor.Hex("#DA3C0E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
