using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 旋焰·卷缠（tq_xuanyan_juanchan）：sprite_028「旋焰」的控制技。
    /// 母题 Chain#2；火缎顺着来势缠上手腕腰侧，越收越紧，人被卷得站不稳脚。
    /// </summary>
    public sealed class PxTechXuanyanJuanchan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xuanyan_juanchan", "旋焰·卷缠", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 4753,
            228f, 150f, 114f, 124f, 2.2f,
            0.4f, 50f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDFC0"), PxColor.Hex("#FFBC80"), PxColor.Hex("#FF7412"), PxColor.Hex("#D05A10"), PxColor.Hex("#923C0C"), PxColor.Hex("#532108"), PxColor.Hex("#351607"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDFC0"), PxColor.Hex("#FFAA39"), PxColor.Hex("#FF7412"), PxColor.Hex("#DA5310") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
