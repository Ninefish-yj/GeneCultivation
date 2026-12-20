using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·引绒（tq_huozhong_yinrong）：sprite_031「火种」的变化技。
    /// 母题 Mark#3；一点火星沾在衣角绒屑上留下焦痕，看着弱，却已把人引向易燃处。
    /// </summary>
    public sealed class PxTechHuozhongYinrong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong_yinrong", "火种·引绒", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 5170,
            228f, 150f, 114f, 124f, 1.8f,
            0.36f, 40f, 0.45f, 0f, 4,
            new uint[] { PxColor.Hex("#FFEAC6"), PxColor.Hex("#FFD28D"), PxColor.Hex("#FFA830"), PxColor.Hex("#D07C24"), PxColor.Hex("#925018"), PxColor.Hex("#532D0E"), PxColor.Hex("#351C0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEAC6"), PxColor.Hex("#FFC448"), PxColor.Hex("#FFA830"), PxColor.Hex("#DA6D1F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
