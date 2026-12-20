using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·烈盘（tq_luxin_liepan）：sprite_042「炉心」的终结技。
    /// 母题 Corona#0；炉心越烧越亮，一轮烈日般的光在身前压开，心火尽数外放。
    /// </summary>
    public sealed class PxTechLuxinLiepan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_liepan", "炉心·烈盘", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 0, 6690,
            252f, 166f, 126f, 138f, 3.2f,
            0.46f, 57.018f, 1f, 0f, 10,
            new uint[] { PxColor.Hex("#FFF8DE"), PxColor.Hex("#FFEFBF"), PxColor.Hex("#FFEEA8"), PxColor.Hex("#D0AB73"), PxColor.Hex("#926C48"), PxColor.Hex("#533C29"), PxColor.Hex("#352419"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF8DE"), PxColor.Hex("#FFE784"), PxColor.Hex("#FFEEA8"), PxColor.Hex("#DA905B") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
