using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·月波（tq_luchao_yuebo）：sprite_041「炉潮」的普攻起手。
    /// 母题 Wave#0；一波热潮从炉底翻出，月牙般贴着地推过去，近者先被顶得一晃。
    /// </summary>
    public sealed class PxTechLuchaoYuebo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_yuebo", "炉潮·月波", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 6461,
            252f, 166f, 126f, 138f, 1.8f,
            0.36f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE6C7"), PxColor.Hex("#FFCB8E"), PxColor.Hex("#FF9832"), PxColor.Hex("#D07225"), PxColor.Hex("#924A19"), PxColor.Hex("#53290F"), PxColor.Hex("#351A0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6C7"), PxColor.Hex("#FFBC49"), PxColor.Hex("#FF9832"), PxColor.Hex("#DA6520") },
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
