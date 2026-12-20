using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炽·日焰（tq_tianchi_riyan）：sprite_117「天炽」的普攻起手。
    /// 母题 Beam#0；身后热意直冲头顶，一道炽白细束自日轮方向射下，被照到的人只觉皮肉发烫，影子被光吞到脚底。
    /// </summary>
    public sealed class PxTechTianchiRiyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianchi_riyan", "天炽·日焰", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 8411,
            228f, 150f, 114f, 124f, 1.6f,
            0.36f, 50f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FFB289"), PxColor.Hex("#FF3A00"), PxColor.Hex("#D03404"), PxColor.Hex("#922405"), PxColor.Hex("#531504"), PxColor.Hex("#350F04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FF8D30"), PxColor.Hex("#FF3A00"), PxColor.Hex("#DA3607") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
