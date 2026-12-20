using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔滴·弹灼（tq_rongdi_tanzhuo）：sprite_016「熔滴」的普攻起手。
    /// 母题 Projectile#2；指尖凝出一滴暗红弹出去，落上甲面还是软的，不炸不响，只一个点慢慢烫进去。
    /// </summary>
    public sealed class PxTechRongdiTanzhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongdi_tanzhuo", "熔滴·弹灼", 204, 136, 102, 112, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 2, 3131,
            204f, 136f, 102f, 112f, 1.6f,
            0.42f, 36f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FFB186"), PxColor.Hex("#FF5A1F"), PxColor.Hex("#D04919"), PxColor.Hex("#923111"), PxColor.Hex("#531C0B"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FF9D40"), PxColor.Hex("#FF5A1F"), PxColor.Hex("#DA4616") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
