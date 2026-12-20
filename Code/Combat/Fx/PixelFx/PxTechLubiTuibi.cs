using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉壁·推壁（tq_lubi_tuibi）：sprite_039「炉壁」的普攻起手。
    /// 母题 Wall#0；抬手朝前一推，一道热壁压近身去，势沉而不烈，先把人顶退。
    /// </summary>
    public sealed class PxTechLubiTuibi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lubi_tuibi", "炉壁·推壁", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 0, 6178,
            252f, 166f, 126f, 138f, 1.6f,
            0.38f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEFD5"), PxColor.Hex("#FFDDAC"), PxColor.Hex("#FFC27A"), PxColor.Hex("#D08E55"), PxColor.Hex("#925B36"), PxColor.Hex("#53321F"), PxColor.Hex("#351F13"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFD5"), PxColor.Hex("#FFD16D"), PxColor.Hex("#FFC27A"), PxColor.Hex("#DA7A44") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
