using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符焰·推轮（tq_fuyan_tui）：sprite_089「符焰」的普攻起手。
    /// 母题 Wave#0；并指画完最后一笔，笔尾烧成半轮红火，往前一推成弧面压过去。
    /// </summary>
    public sealed class PxTechFuyanTui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fuyan_tui", "符焰·推轮", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 4716,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 50f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FCE5C5"), PxColor.Hex("#FAC88A"), PxColor.Hex("#F2902A"), PxColor.Hex("#C76D20"), PxColor.Hex("#8D4716"), PxColor.Hex("#50270D"), PxColor.Hex("#341909"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE5C5"), PxColor.Hex("#F8B845"), PxColor.Hex("#F2902A"), PxColor.Hex("#D3611C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
