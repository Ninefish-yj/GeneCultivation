using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·碎喷（tq_tanbao_shen）：sprite_086「炭爆」的特征技。
    /// 母题 Burst#4；裂炭裹着碎红点满天喷出，热屑落地还在明灭，炸过的灰却再也点不着。
    /// </summary>
    public sealed class PxTechTanbaoShen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanbao_shen", "炭爆·碎喷", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 4, 4332,
            180f, 124f, 90f, 102f, 2.6f,
            0.42f, 56f, 0.6f, 0f, 11,
            new uint[] { PxColor.Hex("#F8DBC2"), PxColor.Hex("#F1B384"), PxColor.Hex("#DE5E1C"), PxColor.Hex("#BA4C17"), PxColor.Hex("#853310"), PxColor.Hex("#4B1C0A"), PxColor.Hex("#321308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F8DBC2"), PxColor.Hex("#EE9F3E"), PxColor.Hex("#DE5E1C"), PxColor.Hex("#C94815") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
