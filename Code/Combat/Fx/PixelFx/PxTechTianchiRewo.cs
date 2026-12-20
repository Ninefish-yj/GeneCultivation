using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炽·热涡（tq_tianchi_rewo）：sprite_117「天炽」的控制技。
    /// 母题 Vortex#3；白光之下热浪在地面卷成热涡，旋流把来敌裹在当中，脚步被热气拖慢，周身光压令人难以立身。
    /// </summary>
    public sealed class PxTechTianchiRewo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianchi_rewo", "天炽·热涡", 228, 150, 114, 124, 2.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 3, 8454,
            228f, 150f, 114f, 124f, 2.7f,
            0.42f, 56f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FFAF89"), PxColor.Hex("#FF3200"), PxColor.Hex("#D02F04"), PxColor.Hex("#922105"), PxColor.Hex("#531304"), PxColor.Hex("#350E04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE2D0"), PxColor.Hex("#FF8930"), PxColor.Hex("#FF3200"), PxColor.Hex("#DA3207") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
