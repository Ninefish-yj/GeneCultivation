using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫焰·环火（tq_jieyan_huohuo）：sprite_124「劫焰」的特征技。
    /// 母题 Field#0；劫焰摊成外环火舌，不分昼夜地烧着，焰里的人和物都在褪色，火不见旺，柴却在尽。
    /// </summary>
    public sealed class PxTechJieyanHuohuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_huohuo", "劫焰·环火", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 1323,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FBE9D5"), PxColor.Hex("#F4C298"), PxColor.Hex("#E06A2A"), PxColor.Hex("#BB5420"), PxColor.Hex("#863816"), PxColor.Hex("#4C1F0D"), PxColor.Hex("#321509"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE9D5"), PxColor.Hex("#F0A545"), PxColor.Hex("#E06A2A"), PxColor.Hex("#CA4E1C") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawTailResidue(p);
        }

        /// <summary>收尾余烬：主母题淡出后，贴地留几点暖色残火，避免末段连续空帧。</summary>
        private void DrawTailResidue(PxPainter p)
        {
            float t = _fx.T;
            if (t < _fx.Dur - 0.16f) return;
            float R = _fx.Radius;
            p.Ellipse(0f, 0.6f, R * 0.28f, R * 0.15f, _fx.Pal[5], 0.85f);
            for (int i = 0; i < 4; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 61) * R * 0.30f;
                float y = -1f - 2f * PxStick.H(_fx.Seed, i, 62);
                p.Dot(x, y, i % 2 == 0 ? _fx.Spark[3] : _fx.Pal[5], 1f);
            }
        }
    }
}
