using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭红·环烤（tq_tanhong_huan）：sprite_085「炭红」的特征技。
    /// 母题 Wall#4；炭红沿圈烧得发沉，越走越烫，站定反而好些，谁也不敢在圈里迈脚。
    /// </summary>
    public sealed class PxTechTanhongHuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanhong_huan", "炭红·环烤", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 4, 4235,
            180f, 124f, 90f, 102f, 3f,
            0.4f, 54f, 0.55f, 0f, 9,
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F3B887"), PxColor.Hex("#E26A22"), PxColor.Hex("#BD541B"), PxColor.Hex("#873812"), PxColor.Hex("#4C1F0B"), PxColor.Hex("#321508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F0A541"), PxColor.Hex("#E26A22"), PxColor.Hex("#CB4E18") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
