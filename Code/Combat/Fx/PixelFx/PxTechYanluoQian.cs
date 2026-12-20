using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟罗·牵网（tq_yanluo_qian）：sprite_080「烟罗」的普攻起手。
    /// 母题 Beam#0；十指一牵，半空浮起一张灰红的罗网，网眼里火屑细如飞尘。
    /// </summary>
    public sealed class PxTechYanluoQian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanluo_qian", "烟罗·牵网", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 3485,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 50f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#E5DDCE"), PxColor.Hex("#C9B89C"), PxColor.Hex("#7E6A54"), PxColor.Hex("#7B543C"), PxColor.Hex("#5F3826"), PxColor.Hex("#361F16"), PxColor.Hex("#26150E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E5DDCE"), PxColor.Hex("#BEA55A"), PxColor.Hex("#7E6A54"), PxColor.Hex("#994E31") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
