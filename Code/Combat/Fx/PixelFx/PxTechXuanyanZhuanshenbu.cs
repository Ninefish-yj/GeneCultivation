using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 旋焰·转身步（tq_xuanyan_zhuanshenbu）：sprite_028「旋焰」的身法技。
    /// 母题 Dash#1；借着涡势斜身一转，残影留在原处，人已滑到涡边另一侧。
    /// </summary>
    public sealed class PxTechXuanyanZhuanshenbu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xuanyan_zhuanshenbu", "旋焰·转身步", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 1, 4850,
            228f, 150f, 114f, 124f, 1.5f,
            0.32f, 48f, 0.5f, -12f, 4,
            new uint[] { PxColor.Hex("#FFE7C8"), PxColor.Hex("#FFCC90"), PxColor.Hex("#FF9A38"), PxColor.Hex("#D07329"), PxColor.Hex("#924B1B"), PxColor.Hex("#532A10"), PxColor.Hex("#351A0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C8"), PxColor.Hex("#FFBD4C"), PxColor.Hex("#FF9A38"), PxColor.Hex("#DA6623") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
