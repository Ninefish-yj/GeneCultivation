using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·踩裂（tq_tanbao_cai）：sprite_086「炭爆」的普攻起手。
    /// 母题 Burst#0；后退半步一脚踩向闷到极处的炭块，热气轰然炸开，近者先被震得耳膜一紧。
    /// </summary>
    public sealed class PxTechTanbaoCai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanbao_cai", "炭爆·踩裂", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 4360,
            180f, 124f, 90f, 102f, 1.6f,
            0.36f, 52f, 0.55f, 0f, 9,
            new uint[] { PxColor.Hex("#F8DBC2"), PxColor.Hex("#F1B384"), PxColor.Hex("#DE5E1C"), PxColor.Hex("#BA4C17"), PxColor.Hex("#853310"), PxColor.Hex("#4B1C0A"), PxColor.Hex("#321308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F8DBC2"), PxColor.Hex("#EE9F3E"), PxColor.Hex("#DE5E1C"), PxColor.Hex("#C94815") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
