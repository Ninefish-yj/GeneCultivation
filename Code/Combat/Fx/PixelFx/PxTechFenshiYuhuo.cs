using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·余火（tq_fenshi_yuhuo）：sprite_135「焚世」的普攻起手。
    /// 母题 Projectile#1；把一世余温捻成一点火芯弹出去，钉进甲面后拖出一道烧白的尾痕。
    /// </summary>
    public sealed class PxTechFenshiYuhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_yuhuo", "焚世·余火", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 2690,
            252f, 166f, 126f, 138f, 1.8f,
            0.46f, 54f, 0.45f, -4f, 6,
            new uint[] { PxColor.Hex("#FFF6E3"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFD8A0"), PxColor.Hex("#D09C6E"), PxColor.Hex("#926445"), PxColor.Hex("#533727"), PxColor.Hex("#352218"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E3"), PxColor.Hex("#FFDC80"), PxColor.Hex("#FFD8A0"), PxColor.Hex("#DA8557") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
