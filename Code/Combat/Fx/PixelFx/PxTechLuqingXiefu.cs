using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉倾·泻釜（tq_luqing_xiefu）：sprite_044「炉倾」的特征技。
    /// 母题 Field#5；整座天炉往侧里一倾，炉底火、炉壁灰、炉心光一齐泻下。
    /// </summary>
    public sealed class PxTechLuqingXiefu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luqing_xiefu", "炉倾·泻釜", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 6870,
            252f, 166f, 126f, 138f, 3.2f,
            0.44f, 60f, 0.7f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE8D0"), PxColor.Hex("#FFC089"), PxColor.Hex("#FF6200"), PxColor.Hex("#D04E04"), PxColor.Hex("#923405"), PxColor.Hex("#531D04"), PxColor.Hex("#351404"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE8D0"), PxColor.Hex("#FFA130"), PxColor.Hex("#FF6200"), PxColor.Hex("#DA4A07") },
            2, false);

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
            if (t < _fx.Dur - 0.14f) return;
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
