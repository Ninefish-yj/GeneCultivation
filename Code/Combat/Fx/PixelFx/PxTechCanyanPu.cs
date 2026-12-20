using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 残焰·扑出（tq_canyan_pu）：sprite_090「残焰」的普攻起手。
    /// 母题 Burst#2；风把掌心那点红一压，它又昂头扑出，忽明忽暗之间仍是热的。
    /// </summary>
    public sealed class PxTechCanyanPu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-canyan_pu", "残焰·扑出", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 2, 4852,
            180f, 124f, 90f, 102f, 1.6f,
            0.38f, 44f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#F9E4C8"), PxColor.Hex("#F2C591"), PxColor.Hex("#E08A3A"), PxColor.Hex("#BB692A"), PxColor.Hex("#86441C"), PxColor.Hex("#4C2611"), PxColor.Hex("#32180B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E4C8"), PxColor.Hex("#F0B54D"), PxColor.Hex("#E08A3A"), PxColor.Hex("#CA5E24") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
