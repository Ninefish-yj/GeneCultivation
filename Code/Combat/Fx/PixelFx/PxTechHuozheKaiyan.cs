using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火折·开焰（tq_huozhe_kaiyan）：sprite_054「火折」的普攻起手。
    /// 母题 Projectile#1；袖里火折子掐开一头，手腕一抖，袖口吐出一道平直短红，快、准，也只够这一口。
    /// </summary>
    public sealed class PxTechHuozheKaiyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhe_kaiyan", "火折·开焰", 180, 124, 90, 102, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 8167,
            180f, 124f, 90f, 102f, 1.4f,
            0.34f, 46f, 0.35f, 0f, 5,
            new uint[] { PxColor.Hex("#FBE8CB"), PxColor.Hex("#F6CE97"), PxColor.Hex("#EAA048"), PxColor.Hex("#C27734"), PxColor.Hex("#8A4D22"), PxColor.Hex("#4E2B14"), PxColor.Hex("#331B0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE8CB"), PxColor.Hex("#F4C054"), PxColor.Hex("#EAA048"), PxColor.Hex("#CF692B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
