using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·扣界（tq_tianlujiangshi_koujie）：sprite_045「天炉降世」的特征技。
    /// 母题 Cage#0；一座无形天炉自天上扣下，炉身即为边界，炉内自成火界。
    /// </summary>
    public sealed class PxTechTianlujiangshiKoujie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_koujie", "天炉降世·扣界", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 6998,
            252f, 166f, 126f, 138f, 3.2f,
            0.44f, 60f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FFB689"), PxColor.Hex("#FF4400"), PxColor.Hex("#D03A04"), PxColor.Hex("#922805"), PxColor.Hex("#531704"), PxColor.Hex("#351004"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FF9230"), PxColor.Hex("#FF4400"), PxColor.Hex("#DA3B07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
