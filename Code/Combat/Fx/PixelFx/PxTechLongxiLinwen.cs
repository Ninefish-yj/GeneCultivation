using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·鳞纹（tq_longxi_linwen）：sprite_119「龙息」的护体技。
    /// 母题 BuffAura#3；鳞缝热意顺着双臂浮出热浪竖纹，热纹贴在皮肉下渐次铺开，气力随热意回升，护住下半身边际。
    /// </summary>
    public sealed class PxTechLongxiLinwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_linwen", "龙息·鳞纹", 228, 150, 114, 124, 2.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 3, 8744,
            228f, 150f, 114f, 124f, 2.9f,
            0.34f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDCC2"), PxColor.Hex("#FFB583"), PxColor.Hex("#FF6418"), PxColor.Hex("#D05014"), PxColor.Hex("#92350E"), PxColor.Hex("#531E09"), PxColor.Hex("#351407"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC2"), PxColor.Hex("#FFA23C"), PxColor.Hex("#FF6418"), PxColor.Hex("#DA4B13") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
