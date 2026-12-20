using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤羽·羽鞭（tq_chiyu_yubian）：sprite_113「赤羽」的控制技。
    /// 母题 Chain#4；背后赤羽甩出长鞭般的热弧缠住对方手腕，红羽一收一紧，火气逼得人手臂发软，招式滞在半途。
    /// </summary>
    public sealed class PxTechChiyuYubian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyu_yubian", "赤羽·羽鞭", 228, 150, 114, 124, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 4, 7882,
            228f, 150f, 114f, 124f, 2.3f,
            0.4f, 49.362f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE1C3"), PxColor.Hex("#FFC086"), PxColor.Hex("#FF7E20"), PxColor.Hex("#D06119"), PxColor.Hex("#924012"), PxColor.Hex("#53240B"), PxColor.Hex("#351708"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE1C3"), PxColor.Hex("#FFAF40"), PxColor.Hex("#FF7E20"), PxColor.Hex("#DA5817") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
