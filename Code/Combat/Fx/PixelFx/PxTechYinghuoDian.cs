using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 萤火·点萤（tq_yinghuo_dian）：sprite_081「萤火」的普攻起手。
    /// 母题 Projectile#0；捏出一点黄绿萤光抛出去，忽明忽暗地飘，专挑没遮住的缝隙往里钻。
    /// </summary>
    public sealed class PxTechYinghuoDian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinghuo_dian", "萤火·点萤", 180, 124, 90, 102, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 3692,
            180f, 124f, 90f, 102f, 1.4f,
            0.34f, 42f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FBEFD0"), PxColor.Hex("#F6DEA0"), PxColor.Hex("#E9C45E"), PxColor.Hex("#C18F42"), PxColor.Hex("#8A5C2A"), PxColor.Hex("#4E3319"), PxColor.Hex("#331F10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBEFD0"), PxColor.Hex("#F4D25F"), PxColor.Hex("#E9C45E"), PxColor.Hex("#CE7B36") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
