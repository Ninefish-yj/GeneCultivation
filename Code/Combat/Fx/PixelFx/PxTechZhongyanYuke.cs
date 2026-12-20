using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·余壳（tq_zhongyan_yuke）：sprite_134「终炎」的护体技。
    /// 母题 Shield#0；最后余白收拢成一层素白薄壳贴在身外，此后再无火焰能越过此壳一步。
    /// </summary>
    public sealed class PxTechZhongyanYuke : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_yuke", "终炎·余壳", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 2681,
            252f, 166f, 126f, 138f, 2.4f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFF4DA"), PxColor.Hex("#FFFCEE"), PxColor.Hex("#D0B4A1"), PxColor.Hex("#927264"), PxColor.Hex("#533F38"), PxColor.Hex("#352621"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFEEA7"), PxColor.Hex("#FFFCEE"), PxColor.Hex("#DA977E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
