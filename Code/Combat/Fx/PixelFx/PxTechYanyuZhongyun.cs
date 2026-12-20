using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎狱降临·三重晕（tq_yanyu_zhongyun）：sprite_024「炎狱降临」的特征技。
    /// 母题 Corona#4；三重赤光在地界上叠起，炉压一层层落下，困在中央的人被夺去喘息之机，连站都难站稳。
    /// </summary>
    public sealed class PxTechYanyuZhongyun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanyu_zhongyun", "炎狱降临·三重晕", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 4, 4253,
            204f, 136f, 102f, 112f, 3f,
            0.38f, 45.614f, 0.8f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD0C0"), PxColor.Hex("#FF9D7F"), PxColor.Hex("#FF2A10"), PxColor.Hex("#D0290F"), PxColor.Hex("#921E0B"), PxColor.Hex("#531107"), PxColor.Hex("#350D06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD0C0"), PxColor.Hex("#FF8538"), PxColor.Hex("#FF2A10"), PxColor.Hex("#DA2E0F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
