using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火盆·搁盆（tq_huopen_pen）：sprite_073「火盆」的普攻起手。
    /// 母题 Field#1；怀里的热气倒进一只盆里，盆沿腾起一小圈红火，只够围坐两三个人。
    /// </summary>
    public sealed class PxTechHuopenPen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huopen_pen", "火盆·搁盆", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 2596,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F2C18F"), PxColor.Hex("#E08036"), PxColor.Hex("#BB6228"), PxColor.Hex("#86401A"), PxColor.Hex("#4C2410"), PxColor.Hex("#32170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F0B04B"), PxColor.Hex("#E08036"), PxColor.Hex("#CA5922") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
