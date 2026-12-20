using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·余白（tq_zhongyan_yubai）：sprite_134「终炎」的普攻起手。
    /// 母题 Projectile#1；最后一点余白脱手成一线，平直送向前方，看似素淡，落点却已是火路的尽头。
    /// </summary>
    public sealed class PxTechZhongyanYubai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_yubai", "终炎·余白", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 2630,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 52f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF9EA"), PxColor.Hex("#FFF1D3"), PxColor.Hex("#FFF4D8"), PxColor.Hex("#D0AF93"), PxColor.Hex("#926F5B"), PxColor.Hex("#533D33"), PxColor.Hex("#35251E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF9EA"), PxColor.Hex("#FFEA9C"), PxColor.Hex("#FFF4D8"), PxColor.Hex("#DA9373") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
