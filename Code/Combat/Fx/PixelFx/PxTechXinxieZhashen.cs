using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 薪屑·扎身（tq_xinxie_zhashen）：sprite_058「薪屑」的特征技。
    /// 母题 Thrust#5；碎木屑带着火星如连刺雨般扑面扎来，挠人最痒也最轻，拍不干净那点余烫。
    /// </summary>
    public sealed class PxTechXinxieZhashen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinxie_zhashen", "薪屑·扎身", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 5, 8678,
            180f, 124f, 90f, 102f, 2.4f,
            0.4f, 52f, 0.55f, 0f, 9,
            new uint[] { PxColor.Hex("#FCEAD0"), PxColor.Hex("#FAD2A2"), PxColor.Hex("#F2A862"), PxColor.Hex("#C77C45"), PxColor.Hex("#8D502C"), PxColor.Hex("#502D19"), PxColor.Hex("#341C10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEAD0"), PxColor.Hex("#F8C461"), PxColor.Hex("#F2A862"), PxColor.Hex("#D36D38") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
