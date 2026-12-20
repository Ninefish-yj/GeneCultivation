using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶膛·膛门（tq_zhaotang_tangmen）：sprite_070「灶膛」的普攻起手。
    /// 母题 Wall#0；膛门一拉开，火幕贴着地皮扑出三尺，卷得着门口的，卷不着院子里的。
    /// </summary>
    public sealed class PxTechZhaotangTangmen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhaotang_tangmen", "灶膛·膛门", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 0, 2209,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FAE3C8"), PxColor.Hex("#F5C38F"), PxColor.Hex("#E88636"), PxColor.Hex("#C16628"), PxColor.Hex("#89431A"), PxColor.Hex("#4E2510"), PxColor.Hex("#33180B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE3C8"), PxColor.Hex("#F4B34B"), PxColor.Hex("#E88636"), PxColor.Hex("#CE5C22") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
