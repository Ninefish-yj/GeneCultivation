using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 枷焰·火环（tq_jiaxian_huanquan）：sprite_021「枷焰」的普攻起手。
    /// 母题 Burst#0；火落地成一环亮圈，圈里的热像无形的枷，踩进圈的人试着抬脚，脚却像被地咬住了。
    /// </summary>
    public sealed class PxTechJiaxianHuanquan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaxian_huanquan", "枷焰·火环", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 3838,
            204f, 136f, 102f, 112f, 1.8f,
            0.4f, 40f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD8C2"), PxColor.Hex("#FFAC84"), PxColor.Hex("#FF4F1A"), PxColor.Hex("#D04215"), PxColor.Hex("#922D0F"), PxColor.Hex("#53190A"), PxColor.Hex("#351108"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD8C2"), PxColor.Hex("#FF983D"), PxColor.Hex("#FF4F1A"), PxColor.Hex("#DA4014") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
