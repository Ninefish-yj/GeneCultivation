using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 萤火·钻隙（tq_yinghuo_zuanxi）：sprite_081「萤火」的特征技。
    /// 母题 Projectile#4；那点光绕过袖子贴臂弯钻进去，扎一下细小却清楚，拍掉时只余一点焦味。
    /// </summary>
    public sealed class PxTechYinghuoZuanxi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinghuo_zuanxi", "萤火·钻隙", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 4, 3718,
            180f, 124f, 90f, 102f, 2.2f,
            0.38f, 46f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FBEFD0"), PxColor.Hex("#F6DEA0"), PxColor.Hex("#E9C45E"), PxColor.Hex("#C18F42"), PxColor.Hex("#8A5C2A"), PxColor.Hex("#4E3319"), PxColor.Hex("#331F10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBEFD0"), PxColor.Hex("#F4D25F"), PxColor.Hex("#E9C45E"), PxColor.Hex("#CE7B36") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
