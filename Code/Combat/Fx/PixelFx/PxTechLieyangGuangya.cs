using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烈阳·光压（tq_lieyang_guangya）：sprite_110「烈阳」的变化技。
    /// 母题 Field#2；三重光环压在头顶慢慢收紧，照得人抬不起头，心气被火舔过一样瘪下去，再提不起相争的劲。
    /// </summary>
    public sealed class PxTechLieyangGuangya : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lieyang_guangya", "烈阳·光压", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 7565,
            204f, 136f, 102f, 112f, 2.6f,
            0.4f, 58f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF9C79"), PxColor.Hex("#FF2800"), PxColor.Hex("#D02804"), PxColor.Hex("#921D05"), PxColor.Hex("#531104"), PxColor.Hex("#350D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF8430"), PxColor.Hex("#FF2800"), PxColor.Hex("#DA2D07") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
