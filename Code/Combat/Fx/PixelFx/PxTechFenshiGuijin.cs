using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·一世归烬（tq_fenshi_guijin）：sprite_135「焚世」的终结技。
    /// 母题 Corona#5；一轮火世在身后压成一圈暗环，环心一亮，余波才真正落下。
    /// </summary>
    public sealed class PxTechFenshiGuijin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_guijin", "焚世·一世归烬", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 5, 2844,
            252f, 166f, 126f, 138f, 3.2f,
            0.42f, 57.018f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFF9E9"), PxColor.Hex("#FFEFD0"), PxColor.Hex("#FFEED0"), PxColor.Hex("#D0AB8D"), PxColor.Hex("#926C58"), PxColor.Hex("#533C32"), PxColor.Hex("#35241D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF9E9"), PxColor.Hex("#FFE798"), PxColor.Hex("#FFEED0"), PxColor.Hex("#DA906F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
