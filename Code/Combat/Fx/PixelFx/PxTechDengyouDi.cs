using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯油·滴线（tq_dengyou_di）：sprite_071「灯油」的普攻起手。
    /// 母题 Projectile#1；指尖一弹，一滴油落向脚边，火苗顺着油迹拖出一条细细的亮线。
    /// </summary>
    public sealed class PxTechDengyouDi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dengyou_di", "灯油·滴线", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 2315,
            180f, 124f, 90f, 102f, 1.6f,
            0.36f, 46f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#FAE9CC"), PxColor.Hex("#F4D098"), PxColor.Hex("#E6A54A"), PxColor.Hex("#BF7A35"), PxColor.Hex("#884F22"), PxColor.Hex("#4D2C14"), PxColor.Hex("#321C0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE9CC"), PxColor.Hex("#F2C255"), PxColor.Hex("#E6A54A"), PxColor.Hex("#CD6C2C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
