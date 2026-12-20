using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎啸·还波（tq_yanxiao_huanbo）：sprite_108「炎啸」的特征技。
    /// 母题 Wave#1；短羽般的热浪一震再震，三重波浪接连扑到，火星落在衣甲上舔出一道发红的焦痕。
    /// </summary>
    public sealed class PxTechYanxiaoHuanbo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanxiao_huanbo", "炎啸·还波", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 7200,
            204f, 136f, 102f, 112f, 2.8f,
            0.34f, 53f, 0.8f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDBC3"), PxColor.Hex("#FFB485"), PxColor.Hex("#FF601E"), PxColor.Hex("#D04D18"), PxColor.Hex("#923411"), PxColor.Hex("#531D0A"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBC3"), PxColor.Hex("#FFA03F"), PxColor.Hex("#FF601E"), PxColor.Hex("#DA4916") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
