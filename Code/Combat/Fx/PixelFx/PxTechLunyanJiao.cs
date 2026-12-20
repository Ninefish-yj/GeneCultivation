using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轮焰·绞（tq_lunyan_jiao）：sprite_036「轮焰」的控制技。
    /// 母题 Chain#0；折线火索来回绞紧，对面被缠得一滞，连脚步都跟不上轮转。
    /// </summary>
    public sealed class PxTechLunyanJiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lunyan_jiao", "轮焰·绞", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 5865,
            228f, 150f, 114f, 124f, 2.4f,
            0.4f, 54f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FFBC8B"), PxColor.Hex("#FF5606"), PxColor.Hex("#D04608"), PxColor.Hex("#923007"), PxColor.Hex("#531B05"), PxColor.Hex("#351205"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FF9B33"), PxColor.Hex("#FF5606"), PxColor.Hex("#DA440A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
