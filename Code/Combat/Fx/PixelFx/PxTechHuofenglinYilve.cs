using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·翼掠（tq_huofenglin_yilve）：sprite_116「火凤临」的普攻起手。
    /// 母题 Slash#5；焰翅回掠划出一道回旋火弧，热风贴着地皮扫过，所过之处焦痕一线，人形火光已压到近前。
    /// </summary>
    public sealed class PxTechHuofenglinYilve : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_yilve", "火凤临·翼掠", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 5, 8270,
            228f, 150f, 114f, 124f, 1.8f,
            0.36f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FFB889"), PxColor.Hex("#FF4A00"), PxColor.Hex("#D03E04"), PxColor.Hex("#922B05"), PxColor.Hex("#531804"), PxColor.Hex("#351104"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FF9530"), PxColor.Hex("#FF4A00"), PxColor.Hex("#DA3E07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
