using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 残焰·余扑（tq_canyan_cu）：sprite_090「残焰」的特征技。
    /// 母题 Burst#1；一簇残焰退回来前再燎一口，火势已去一半，这一下便是它最后的余力。
    /// </summary>
    public sealed class PxTechCanyanCu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-canyan_cu", "残焰·余扑", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 4874,
            180f, 124f, 90f, 102f, 2.4f,
            0.42f, 46f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#F9E4C8"), PxColor.Hex("#F2C591"), PxColor.Hex("#E08A3A"), PxColor.Hex("#BB692A"), PxColor.Hex("#86441C"), PxColor.Hex("#4C2611"), PxColor.Hex("#32180B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E4C8"), PxColor.Hex("#F0B54D"), PxColor.Hex("#E08A3A"), PxColor.Hex("#CA5E24") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
