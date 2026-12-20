using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱火·挫胆（tq_yuhuo_danduan）：sprite_020「狱火」的特征技。
    /// 母题 Roar#1；暗焰贴着肩背压下，胆气被挫得抬不起手，对手越打越畏缩，一身力气难落到实处。
    /// </summary>
    public sealed class PxTechYuhuoDanduan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuhuo_danduan", "狱火·挫胆", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 1, 3687,
            204f, 136f, 102f, 112f, 2.4f,
            0.38f, 44f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFD7CC"), PxColor.Hex("#FFAB98"), PxColor.Hex("#FF4B49"), PxColor.Hex("#D03F36"), PxColor.Hex("#922B23"), PxColor.Hex("#531814"), PxColor.Hex("#35110D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7CC"), PxColor.Hex("#FF9654"), PxColor.Hex("#FF4B49"), PxColor.Hex("#DA3E2C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
