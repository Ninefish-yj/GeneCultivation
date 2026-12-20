using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤羽·贴背（tq_chiyu_tiebei）：sprite_113「赤羽」的特征技。
    /// 母题 BuffAura#1；短羽上烧起赤色，一片片贴上脊背与臂膀，热光顺着脊背铺开，力气随之涨起，出手便带着火意。
    /// </summary>
    public sealed class PxTechChiyuTiebei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyu_tiebei", "赤羽·贴背", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 7891,
            228f, 150f, 114f, 124f, 2.8f,
            0.36f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE6C9"), PxColor.Hex("#FFCA92"), PxColor.Hex("#FF963C"), PxColor.Hex("#D0712C"), PxColor.Hex("#92491D"), PxColor.Hex("#532911"), PxColor.Hex("#351A0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6C9"), PxColor.Hex("#FFBB4E"), PxColor.Hex("#FF963C"), PxColor.Hex("#DA6425") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
