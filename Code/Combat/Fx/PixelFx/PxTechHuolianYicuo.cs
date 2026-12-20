using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火镰·相错（tq_huolian_yicuo）：sprite_049「火镰」的普攻起手。
    /// 母题 Slash#0；两片火镰在掌边一错，磕出一道平直热锋，擦过皮肉只留一道发白的红痕。
    /// </summary>
    public sealed class PxTechHuolianYicuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huolian_yicuo", "火镰·相错", 180, 124, 90, 102, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 7485,
            180f, 124f, 90f, 102f, 1.4f,
            0.34f, 50f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FCE8CD"), PxColor.Hex("#F9CE9A"), PxColor.Hex("#F0A050"), PxColor.Hex("#C67739"), PxColor.Hex("#8C4D25"), PxColor.Hex("#4F2B16"), PxColor.Hex("#341B0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE8CD"), PxColor.Hex("#F8C058"), PxColor.Hex("#F0A050"), PxColor.Hex("#D2692F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
