using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭火·焦印（tq_tanhuo_lao）：sprite_084「炭火」的特征技。
    /// 母题 Mark#3；炭心闷烫在衣料上烙出一块焦痕，拍掉之前那一下最灼人，印在便算留了名。
    /// </summary>
    public sealed class PxTechTanhuoLao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanhuo_lao", "炭火·焦印", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 4118,
            180f, 124f, 90f, 102f, 2.4f,
            0.38f, 44f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#F7E0C8"), PxColor.Hex("#EFBE90"), PxColor.Hex("#D87A38"), PxColor.Hex("#B65E29"), PxColor.Hex("#833E1B"), PxColor.Hex("#4A2310"), PxColor.Hex("#31170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E0C8"), PxColor.Hex("#ECAD4C"), PxColor.Hex("#D87A38"), PxColor.Hex("#C65623") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
