using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎啸·催啸（tq_yanxiao_cuixiao）：sprite_108「炎啸」的普攻起手。
    /// 母题 Wave#0；一口带着火星的热啸平直催出去，前排的人被推得接连后退，耳里只余下一阵嗡嗡的闷响。
    /// </summary>
    public sealed class PxTechYanxiaoCuixiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanxiao_cuixiao", "炎啸·催啸", 204, 136, 102, 112, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 7208,
            204f, 136f, 102f, 112f, 1.7f,
            0.36f, 54f, 0.75f, 0f, 5,
            new uint[] { PxColor.Hex("#FFD8C1"), PxColor.Hex("#FFAE81"), PxColor.Hex("#FF5214"), PxColor.Hex("#D04411"), PxColor.Hex("#922E0D"), PxColor.Hex("#531A08"), PxColor.Hex("#351207"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD8C1"), PxColor.Hex("#FF993A"), PxColor.Hex("#FF5214"), PxColor.Hex("#DA4211") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
