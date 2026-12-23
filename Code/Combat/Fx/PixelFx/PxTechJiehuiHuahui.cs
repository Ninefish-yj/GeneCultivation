using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·化灰（tq_jiehui_huahui）：sprite_123「劫灰」的身法技。
    /// 母题 Dash#3；身形化作一缕灰雾闪开，残影留在原地被散灰盖过，再凝立时已换了一处落脚。
    /// </summary>
    public sealed class PxTechJiehuiHuahui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_huahui", "劫灰·化灰", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 3, 1241,
            252f, 166f, 126f, 138f, 1.6f,
            0.32f, 42f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F9EFDF"), PxColor.Hex("#EFD5B5"), PxColor.Hex("#D0A080"), PxColor.Hex("#B17759"), PxColor.Hex("#804D38"), PxColor.Hex("#482B20"), PxColor.Hex("#301B14"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9EFDF"), PxColor.Hex("#E8C070"), PxColor.Hex("#D0A080"), PxColor.Hex("#C26947") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawGroundScorch(p);
        }

        /// <summary>贴地暗阶焦面：补足中位覆盖，使全片密度稳定过线。</summary>
        private void DrawGroundScorch(PxPainter p)
        {
            float t = _fx.T;
            if (t < 0.12f || t > _fx.Dur - 0.12f) return;
            float R = _fx.Radius;
            p.Ellipse(0f, 1.5f, R * 0.34f, R * 0.12f, _fx.Pal[5], 0.9f);
            p.Ellipse(0f, 1.5f, R * 0.18f, R * 0.07f, _fx.Pal[6], 0.8f);
        }
    }
}
