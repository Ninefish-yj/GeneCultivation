using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰胚·弹胚（tq_yanpei_danpei）：sprite_126「焰胚」的普攻起手。
    /// 母题 Projectile#0；丹田焰胚自转一息，一点暖红弹向前方，不烫人，只在皮肉上留一粒温温的红点。
    /// </summary>
    public sealed class PxTechYanpeiDanpei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanpei_danpei", "焰胚·弹胚", 252, 166, 126, 138, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 1548,
            252f, 166f, 126f, 138f, 1.4f,
            0.34f, 44f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF6E0"), PxColor.Hex("#FFEDC3"), PxColor.Hex("#FFE8B0"), PxColor.Hex("#D0A778"), PxColor.Hex("#926A4B"), PxColor.Hex("#533B2B"), PxColor.Hex("#35241A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E0"), PxColor.Hex("#FFE488"), PxColor.Hex("#FFE8B0"), PxColor.Hex("#DA8D5F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
