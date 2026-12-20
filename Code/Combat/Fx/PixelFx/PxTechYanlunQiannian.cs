using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰轮·千碾（tq_yanlun_qiannian）：sprite_034「焰轮」的终结技。
    /// 母题 Vortex#4；火轮在场上兜转千遍，环环相压，路过的地面都被碾得发红发软。
    /// </summary>
    public sealed class PxTechYanlunQiannian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_qiannian", "焰轮·千碾", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 4, 5591,
            228f, 150f, 114f, 124f, 3f,
            0.44f, 58f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE6C8"), PxColor.Hex("#FFCB90"), PxColor.Hex("#FF9838"), PxColor.Hex("#D07229"), PxColor.Hex("#924A1B"), PxColor.Hex("#532910"), PxColor.Hex("#351A0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6C8"), PxColor.Hex("#FFBC4C"), PxColor.Hex("#FF9838"), PxColor.Hex("#DA6523") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
