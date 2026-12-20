using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 豆焰·薄壳（tq_douyan_zheke）：sprite_025「豆焰」的护体技。
    /// 母题 Shield#1；把细碎豆焰收拢成一层薄壳贴在身外，小火贴着人转，替人挡下还没散尽的余火与灼风。
    /// </summary>
    public sealed class PxTechDouyanZheke : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-douyan_zheke", "豆焰·薄壳", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 4406,
            228f, 150f, 114f, 124f, 2.6f,
            0.36f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF6DC"), PxColor.Hex("#FFEDBB"), PxColor.Hex("#FFE89D"), PxColor.Hex("#D0A76C"), PxColor.Hex("#926A44"), PxColor.Hex("#533B26"), PxColor.Hex("#352417"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6DC"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFE89D"), PxColor.Hex("#DA8D56") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
