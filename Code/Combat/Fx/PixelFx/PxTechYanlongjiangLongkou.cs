using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·龙口（tq_yanlongjiang_longkou）：sprite_122「炎龙降」的终结技。
    /// 母题 Summon#4；完整炎龙自高空压下，龙口一张吞尽身前一切，落定后龙影缓缓散入满地赤红火光。
    /// </summary>
    public sealed class PxTechYanlongjiangLongkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_longkou", "炎龙降·龙口", 228, 150, 114, 124, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Summon, 4, 1145,
            228f, 150f, 114f, 124f, 3.2f,
            0.5f, 62f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FFAF89"), PxColor.Hex("#FF3000"), PxColor.Hex("#D02D04"), PxColor.Hex("#922005"), PxColor.Hex("#531204"), PxColor.Hex("#350E04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FF8830"), PxColor.Hex("#FF3000"), PxColor.Hex("#DA3107") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
