using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回燃·推火（tq_huituran_tuihuo）：sprite_033「回燃」的普攻起手。
    /// 母题 Wave#0；先往前逼出一线火浪，看着只是逼退，退路却已被悄悄记下。
    /// </summary>
    public sealed class PxTechHuituranTuihuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huituran_tuihuo", "回燃·推火", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 5411,
            228f, 150f, 114f, 124f, 1.7f,
            0.36f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE5C3"), PxColor.Hex("#FFC986"), PxColor.Hex("#FF9220"), PxColor.Hex("#D06E19"), PxColor.Hex("#924812"), PxColor.Hex("#53280B"), PxColor.Hex("#351908"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5C3"), PxColor.Hex("#FFB940"), PxColor.Hex("#FF9220"), PxColor.Hex("#DA6217") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
