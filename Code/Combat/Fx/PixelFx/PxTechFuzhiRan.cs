using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符纸·自燃（tq_fuzhi_ran）：sprite_087「符纸」的特征技。
    /// 母题 Projectile#0；符纸离手两尺便自卷自燃，火料只那么一点，烧到半途便薄成灰片。
    /// </summary>
    public sealed class PxTechFuzhiRan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fuzhi_ran", "符纸·自燃", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 4460,
            180f, 124f, 90f, 102f, 2.2f,
            0.38f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FAEBCC"), PxColor.Hex("#F5D599"), PxColor.Hex("#E8B04E"), PxColor.Hex("#C18238"), PxColor.Hex("#895424"), PxColor.Hex("#4E2F15"), PxColor.Hex("#331D0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAEBCC"), PxColor.Hex("#F4C857"), PxColor.Hex("#E8B04E"), PxColor.Hex("#CE712E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
