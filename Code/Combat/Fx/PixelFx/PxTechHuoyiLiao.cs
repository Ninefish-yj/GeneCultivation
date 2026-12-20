using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火衣·撩边（tq_huoyi_liao）：sprite_091「火衣」的变化技。
    /// 母题 Mark#0；衣角热膜一撩反扫过去，边上火丝轻轻一蹭，叫人一时气力发沉。
    /// </summary>
    public sealed class PxTechHuoyiLiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyi_liao", "火衣·撩边", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 0, 5091,
            204f, 136f, 102f, 112f, 2.2f,
            0.38f, 44f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F5BD8C"), PxColor.Hex("#E8762E"), PxColor.Hex("#C15B22"), PxColor.Hex("#893C17"), PxColor.Hex("#4E220E"), PxColor.Hex("#33160A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F4AB47"), PxColor.Hex("#E8762E"), PxColor.Hex("#CE541E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
