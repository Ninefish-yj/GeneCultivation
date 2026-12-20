using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余温·拢温（tq_yuwen_long）：sprite_077「余温」的普攻起手。
    /// 母题 Heal#0；死灰里最后一点热被拢进掌心，按在旧伤上，一线疼意随着暖意散开。
    /// </summary>
    public sealed class PxTechYuwenLong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuwen_long", "余温·拢温", 180, 124, 90, 102, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Heal, 0, 3179,
            180f, 124f, 90f, 102f, 2f,
            0.36f, 44f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#F9EBD2"), PxColor.Hex("#F3D5A5"), PxColor.Hex("#E2B06A"), PxColor.Hex("#BD824A"), PxColor.Hex("#87542F"), PxColor.Hex("#4C2F1B"), PxColor.Hex("#321D11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9EBD2"), PxColor.Hex("#F0C865"), PxColor.Hex("#E2B06A"), PxColor.Hex("#CB713C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
