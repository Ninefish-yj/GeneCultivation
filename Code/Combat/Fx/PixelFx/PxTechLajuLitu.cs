using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜡炬·立炬（tq_laju_litu）：sprite_064「蜡炬」的普攻起手。
    /// 母题 BuffAura#1；蜂蜡凝成一支短炬立在脚边，冠形光环拢住方寸，火不大，却稳稳燃着不晃。
    /// </summary>
    public sealed class PxTechLajuLitu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-laju_litu", "蜡炬·立炬", 180, 124, 90, 102, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 1406,
            180f, 124f, 90f, 102f, 2f,
            0.36f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FCEED2"), PxColor.Hex("#F9DCA4"), PxColor.Hex("#F0C068"), PxColor.Hex("#C68C49"), PxColor.Hex("#8C5A2E"), PxColor.Hex("#4F321B"), PxColor.Hex("#341F11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEED2"), PxColor.Hex("#F8D064"), PxColor.Hex("#F0C068"), PxColor.Hex("#D2793B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
