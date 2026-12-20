using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 纸烬·迷眼（tq_zhijin_miyan）：sprite_051「纸烬」的特征技。
    /// 母题 Burst#1；纸灰在半空炸开一团暖尘，呛了肺也烫了脸，风一吹便散，只剩满脸灰意。
    /// </summary>
    public sealed class PxTechZhijinMiyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhijin_miyan", "纸烬·迷眼", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 7720,
            180f, 124f, 90f, 102f, 2.2f,
            0.38f, 48f, 0.7f, 0f, 8,
            new uint[] { PxColor.Hex("#F7ECD5"), PxColor.Hex("#EFD7AC"), PxColor.Hex("#D8B47A"), PxColor.Hex("#B68455"), PxColor.Hex("#835536"), PxColor.Hex("#4A2F1F"), PxColor.Hex("#311E13"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7ECD5"), PxColor.Hex("#ECCA6D"), PxColor.Hex("#D8B47A"), PxColor.Hex("#C67344") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
