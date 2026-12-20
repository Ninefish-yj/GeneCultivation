using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·三环（tq_jieyanlinshi_sanhuan）：sprite_125「劫炎临世」的特征技。
    /// 母题 Field#2；一整个纪元浓缩成三重赤红环场，环环相压，光里万物都被推着往终局那边走。
    /// </summary>
    public sealed class PxTechJieyanlinshiSanhuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_sanhuan", "劫炎临世·三环", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 1417,
            252f, 166f, 126f, 138f, 2.8f,
            0.4f, 58f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FFB389"), PxColor.Hex("#FF3E00"), PxColor.Hex("#D03704"), PxColor.Hex("#922605"), PxColor.Hex("#531504"), PxColor.Hex("#350F04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FF8F30"), PxColor.Hex("#FF3E00"), PxColor.Hex("#DA3807") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
