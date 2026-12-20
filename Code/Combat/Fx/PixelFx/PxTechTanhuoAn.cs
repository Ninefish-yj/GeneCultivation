using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭火·按烙（tq_tanhuo_an）：sprite_084「炭火」的普攻起手。
    /// 母题 Burst#0；攥着烧透的炭块往衣襟上一按，炭不冒火只闷着烫，一缕焦味腾起。
    /// </summary>
    public sealed class PxTechTanhuoAn : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanhuo_an", "炭火·按烙", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 4028,
            180f, 124f, 90f, 102f, 1.5f,
            0.34f, 42f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#F7E0C8"), PxColor.Hex("#EFBE90"), PxColor.Hex("#D87A38"), PxColor.Hex("#B65E29"), PxColor.Hex("#833E1B"), PxColor.Hex("#4A2310"), PxColor.Hex("#31170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E0C8"), PxColor.Hex("#ECAD4C"), PxColor.Hex("#D87A38"), PxColor.Hex("#C65623") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
