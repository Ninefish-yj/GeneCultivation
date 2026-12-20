using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 残烬·灼痕（tq_canjin_zhuoyin）：sprite_012「残烬」的普攻起手。
    /// 母题 Burst#2；从冷灰里拈出一星未死的红，按在目标手背，留下一道不灭的灼痕，风过便再烫一分。
    /// </summary>
    public sealed class PxTechCanjinZhuoyin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-canjin_zhuoyin", "残烬·灼痕", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 2, 2597,
            180f, 124f, 90f, 102f, 1.8f,
            0.42f, 36f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F1DAC8"), PxColor.Hex("#E1B290"), PxColor.Hex("#B85C38"), PxColor.Hex("#A14A29"), PxColor.Hex("#76321B"), PxColor.Hex("#431C10"), PxColor.Hex("#2D130B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F1DAC8"), PxColor.Hex("#DC9E4C"), PxColor.Hex("#B85C38"), PxColor.Hex("#B64723") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
