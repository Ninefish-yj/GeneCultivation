using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 纸烬·扬灰（tq_zhijin_yanghui）：sprite_051「纸烬」的普攻起手。
    /// 母题 Wave#0；写满字的纸烧成带火星的灰，往人脸前一扬，灰浪扑过去先迷了对面的眼。
    /// </summary>
    public sealed class PxTechZhijinYanghui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhijin_yanghui", "纸烬·扬灰", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 7753,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#F4E9D2"), PxColor.Hex("#E8D0A5"), PxColor.Hex("#C9A46A"), PxColor.Hex("#AC7A4A"), PxColor.Hex("#7D4F2F"), PxColor.Hex("#472C1B"), PxColor.Hex("#2F1C11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F4E9D2"), PxColor.Hex("#E4C265"), PxColor.Hex("#C9A46A"), PxColor.Hex("#BE6B3C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
