using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·锁穹（tq_yanlongjiang_suoqiong）：sprite_122「炎龙降」的控制技。
    /// 母题 Cage#0；龙影落定前先竖起四柱顶环，把方圆困在龙身阴影里，逃得慢的便被一并压进火中。
    /// </summary>
    public sealed class PxTechYanlongjiangSuoqiong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_suoqiong", "炎龙降·锁穹", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 1068,
            228f, 150f, 114f, 124f, 2.6f,
            0.42f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FBE0D0"), PxColor.Hex("#F4A989"), PxColor.Hex("#E01E00"), PxColor.Hex("#BB2104"), PxColor.Hex("#861905"), PxColor.Hex("#4C0E04"), PxColor.Hex("#320C04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE0D0"), PxColor.Hex("#F07F30"), PxColor.Hex("#E01E00"), PxColor.Hex("#CA2807") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
