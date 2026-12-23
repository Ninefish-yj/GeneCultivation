using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·震脉（tq_luxin_zhendong）：sprite_042「炉心」的控制技。
    /// 母题 Chain#0；心脉骤然一震，热意顺着对手腕脉折过去，叫人一时力滞。
    /// </summary>
    public sealed class PxTechLuxinZhendong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_zhendong", "炉心·震脉", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 6657,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 52f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF6D8"), PxColor.Hex("#FFEBB3"), PxColor.Hex("#FFE48A"), PxColor.Hex("#D0A45F"), PxColor.Hex("#92683C"), PxColor.Hex("#533A22"), PxColor.Hex("#352315"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6D8"), PxColor.Hex("#FFE275"), PxColor.Hex("#FFE48A"), PxColor.Hex("#DA8B4C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawGroundResidue(p);
            DrawTailResidue(p);
        }

        /// <summary>贴地暗阶过渡：脚下一圈暖褐残火薄垫，全程维持薄体量，避免中位密度偏低。</summary>
        private void DrawGroundResidue(PxPainter p)
        {
            float R = _fx.Radius;
            p.Ellipse(0f, 0.6f, R * 0.55f, 3.0f, _fx.Pal[5], 0.55f);
            for (int i = 0; i < 9; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 71) * R * 0.50f;
                float y = -0.5f - 1.5f * PxStick.H(_fx.Seed, i, 72);
                p.Dot(x, y, _fx.Pal[6], 1f);
            }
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
