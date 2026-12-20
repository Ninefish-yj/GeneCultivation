using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤羽·鳞披（tq_chiyu_linpi）：sprite_113「赤羽」的护体技。
    /// 母题 Shield#1；赤羽在肩臂叠成一片鳞甲般的披护，火打在羽上只留一道白痕，羽缝里仍透着一线暗红。
    /// </summary>
    public sealed class PxTechChiyuLinpi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyu_linpi", "赤羽·鳞披", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 7999,
            228f, 150f, 114f, 124f, 3f,
            0.34f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE2C5"), PxColor.Hex("#FFC389"), PxColor.Hex("#FF8428"), PxColor.Hex("#D0651E"), PxColor.Hex("#924215"), PxColor.Hex("#53250D"), PxColor.Hex("#351809"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE2C5"), PxColor.Hex("#FFB244"), PxColor.Hex("#FF8428"), PxColor.Hex("#DA5B1B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
