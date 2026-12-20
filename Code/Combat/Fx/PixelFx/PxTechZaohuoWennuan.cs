using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶火·温暖（tq_zaohuo_wennuan）：sprite_046「灶火」的特征技。
    /// 母题 Heal#1；把那点红拢到掌心，冷饭寒手都被焐暖，再多的火它不肯给。
    /// </summary>
    public sealed class PxTechZaohuoWennuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zaohuo_wennuan", "灶火·温暖", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Heal, 1, 7079,
            180f, 124f, 90f, 102f, 2.6f,
            0.4f, 44f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE8CF"), PxColor.Hex("#F5CE9F"), PxColor.Hex("#E8A05C"), PxColor.Hex("#C17741"), PxColor.Hex("#894D2A"), PxColor.Hex("#4E2B18"), PxColor.Hex("#331B0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE8CF"), PxColor.Hex("#F4C05E"), PxColor.Hex("#E8A05C"), PxColor.Hex("#CE6935") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
