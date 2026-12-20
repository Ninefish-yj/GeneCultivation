using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·星照（tq_luxing_xingzhao）：sprite_038「炉星」的普攻起手。
    /// 母题 Projectile#1；一粒暗金火星随手弹出，钉在甲面上，尾痕拖出一道细细的烫白。
    /// </summary>
    public sealed class PxTechLuxingXingzhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_xingzhao", "炉星·星照", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 6007,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 46f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF3DD"), PxColor.Hex("#FFE6BC"), PxColor.Hex("#FFD9A0"), PxColor.Hex("#D09D6E"), PxColor.Hex("#926445"), PxColor.Hex("#533827"), PxColor.Hex("#352218"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3DD"), PxColor.Hex("#FFDC80"), PxColor.Hex("#FFD9A0"), PxColor.Hex("#DA8657") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
