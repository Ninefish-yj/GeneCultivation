using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽焰冠·加冠怒（tq_chiyanguan_jiaguan）：sprite_030「炽焰冠」的特征技。
    /// 母题 BuffAura#1；一圈炽焰凝成冠冕戴上，此后出手皆带灼气，怒意随冠焰一同涨起。
    /// </summary>
    public sealed class PxTechChiyanguanJiaguan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyanguan_jiaguan", "炽焰冠·加冠怒", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 5032,
            228f, 150f, 114f, 124f, 2.6f,
            0.4f, 52f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF5D9"), PxColor.Hex("#FFE6A2"), PxColor.Hex("#FFD24A"), PxColor.Hex("#D09835"), PxColor.Hex("#926122"), PxColor.Hex("#533614"), PxColor.Hex("#35210D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF5D9"), PxColor.Hex("#FFD955"), PxColor.Hex("#FFD24A"), PxColor.Hex("#DA822C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
