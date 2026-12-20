using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·天柱（tq_yanlongjiang_tianzhu）：sprite_122「炎龙降」的特征技。
    /// 母题 Rain#2；炎龙化作一根赤红天柱压下，龙鳞龙息一并收束，所过之处万物被碾成温热的灰。
    /// </summary>
    public sealed class PxTechYanlongjiangTianzhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_tianzhu", "炎龙降·天柱", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 2, 1061,
            228f, 150f, 114f, 124f, 2.8f,
            0.44f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE0D0"), PxColor.Hex("#FFAB89"), PxColor.Hex("#FF2400"), PxColor.Hex("#D02504"), PxColor.Hex("#921C05"), PxColor.Hex("#531004"), PxColor.Hex("#350C04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0D0"), PxColor.Hex("#FF8230"), PxColor.Hex("#FF2400"), PxColor.Hex("#DA2B07") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
