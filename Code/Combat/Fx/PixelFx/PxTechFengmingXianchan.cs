using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·弦缠（tq_fengming_xianchan）：sprite_115「凤鸣」的控制技。
    /// 母题 Chain#1；弦音般的热线蛇形绕上对方周身，一声接一声缠紧，人被鸣音扣住心神，一时怔住动作迟滞。
    /// </summary>
    public sealed class PxTechFengmingXianchan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_xianchan", "凤鸣·弦缠", 228, 150, 114, 124, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 8200,
            228f, 150f, 114f, 124f, 2.3f,
            0.4f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD9BE"), PxColor.Hex("#FFAE7B"), PxColor.Hex("#FF5406"), PxColor.Hex("#D04508"), PxColor.Hex("#922F07"), PxColor.Hex("#531A05"), PxColor.Hex("#351205"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD9BE"), PxColor.Hex("#FF9A33"), PxColor.Hex("#FF5406"), PxColor.Hex("#DA430A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
