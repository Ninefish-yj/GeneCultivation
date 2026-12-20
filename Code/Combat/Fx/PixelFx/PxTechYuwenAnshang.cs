using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余温·按伤（tq_yuwen_anshang）：sprite_077「余温」的特征技。
    /// 母题 Heal#3；掌底那点热贴着伤口轻轻一按，护住将散的气力，断骨重伤却暖不开。
    /// </summary>
    public sealed class PxTechYuwenAnshang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuwen_anshang", "余温·按伤", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Heal, 3, 3216,
            180f, 124f, 90f, 102f, 2.8f,
            0.4f, 44f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#F9EBD2"), PxColor.Hex("#F3D5A5"), PxColor.Hex("#E2B06A"), PxColor.Hex("#BD824A"), PxColor.Hex("#87542F"), PxColor.Hex("#4C2F1B"), PxColor.Hex("#321D11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9EBD2"), PxColor.Hex("#F0C865"), PxColor.Hex("#E2B06A"), PxColor.Hex("#CB713C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
