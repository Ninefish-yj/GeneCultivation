using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜂蜡·软蜡（tq_fengla_roula）：sprite_063「蜂蜡」的普攻起手。
    /// 母题 Shield#0；体温化成一团软蜡裹在掌心，泡罩般拢住一只手，先抵得住迎面吹来的冷风。
    /// </summary>
    public sealed class PxTechFenglaRoula : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengla_roula", "蜂蜡·软蜡", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 1346,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 43f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FBECCF"), PxColor.Hex("#F6D79E"), PxColor.Hex("#E9B45A"), PxColor.Hex("#C1843F"), PxColor.Hex("#8A5529"), PxColor.Hex("#4E2F18"), PxColor.Hex("#331E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBECCF"), PxColor.Hex("#F4CA5D"), PxColor.Hex("#E9B45A"), PxColor.Hex("#CE7334") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
