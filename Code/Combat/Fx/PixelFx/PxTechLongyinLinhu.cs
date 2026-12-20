using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·鳞护（tq_longyin_linhu）：sprite_120「龙吟」的护体技。
    /// 母题 Shield#1；长吟反过来护住自身，鳞甲般的暖片叠在身外，闻声而退的冲击，一时近不得身。
    /// </summary>
    public sealed class PxTechLongyinLinhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_linhu", "龙吟·鳞护", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 8868,
            228f, 150f, 114f, 124f, 2.6f,
            0.38f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDDC5"), PxColor.Hex("#FFB88A"), PxColor.Hex("#FF6A2A"), PxColor.Hex("#D05420"), PxColor.Hex("#923816"), PxColor.Hex("#531F0D"), PxColor.Hex("#351509"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDC5"), PxColor.Hex("#FFA545"), PxColor.Hex("#FF6A2A"), PxColor.Hex("#DA4E1C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
