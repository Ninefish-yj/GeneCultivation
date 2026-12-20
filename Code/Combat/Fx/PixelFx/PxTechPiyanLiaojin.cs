using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 披炎·燎近（tq_piyan_liaojin）：sprite_093「披炎」的变化技。
    /// 母题 Mark#3；炎袍翻卷向外一掠，凑近的皮肉先被燎得发麻发弱，焰色只擦着衣角掠过。
    /// </summary>
    public sealed class PxTechPiyanLiaojin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-piyan_liaojin", "披炎·燎近", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 5262,
            204f, 136f, 102f, 112f, 2.2f,
            0.42f, 40f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FAD8C0"), PxColor.Hex("#F5AC7F"), PxColor.Hex("#E84E10"), PxColor.Hex("#C1410F"), PxColor.Hex("#892C0B"), PxColor.Hex("#4E1907"), PxColor.Hex("#331106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD8C0"), PxColor.Hex("#F49738"), PxColor.Hex("#E84E10"), PxColor.Hex("#CE400F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
