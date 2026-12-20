using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·地裂（tq_longnu_dilie）：sprite_121「龙怒」的特征技。
    /// 母题 Burst#0；热意冲破皮肉炸成一片赤红，脚下石板先裂开一圈，近身者被鳞锋热浪一齐扫开。
    /// </summary>
    public sealed class PxTechLongnuDilie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_dilie", "龙怒·地裂", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 8902,
            228f, 150f, 114f, 124f, 2.4f,
            0.38f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FFB18B"), PxColor.Hex("#FF3604"), PxColor.Hex("#D03107"), PxColor.Hex("#922306"), PxColor.Hex("#531405"), PxColor.Hex("#350E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FF8B32"), PxColor.Hex("#FF3604"), PxColor.Hex("#DA3409") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
