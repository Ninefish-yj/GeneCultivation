using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符纸·飞符（tq_fuzhi_fei）：sprite_087「符纸」的普攻起手。
    /// 母题 Projectile#1；画了火纹的黄纸一折飞出手，半空里便自卷成一条短小发亮的火线。
    /// </summary>
    public sealed class PxTechFuzhiFei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fuzhi_fei", "符纸·飞符", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 4456,
            180f, 124f, 90f, 102f, 1.5f,
            0.34f, 44f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FAEBCC"), PxColor.Hex("#F5D599"), PxColor.Hex("#E8B04E"), PxColor.Hex("#C18238"), PxColor.Hex("#895424"), PxColor.Hex("#4E2F15"), PxColor.Hex("#331D0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAEBCC"), PxColor.Hex("#F4C857"), PxColor.Hex("#E8B04E"), PxColor.Hex("#CE712E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
