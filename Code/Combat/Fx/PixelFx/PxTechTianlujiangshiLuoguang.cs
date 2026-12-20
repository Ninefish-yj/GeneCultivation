using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·炉光（tq_tianlujiangshi_luoguang）：sprite_045「天炉降世」的普攻起手。
    /// 母题 Projectile#5；头顶炉影压下，一粒炉光自天落向敌手，砸起一小蓬火星。
    /// </summary>
    public sealed class PxTechTianlujiangshiLuoguang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_luoguang", "天炉降世·炉光", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 5, 6970,
            252f, 166f, 126f, 138f, 1.8f,
            0.4f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FFB989"), PxColor.Hex("#FF4E00"), PxColor.Hex("#D04104"), PxColor.Hex("#922C05"), PxColor.Hex("#531904"), PxColor.Hex("#351104"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FF9730"), PxColor.Hex("#FF4E00"), PxColor.Hex("#DA4007") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
