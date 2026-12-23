using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭星·落火（tq_tanxing_xinghuo）：sprite_048「炭星」的特征技。
    /// 母题 Field#1；炭星落在干草枯叶间摊开一小片火池，够点着引火之物，风一过才舍得亮起来。
    /// </summary>
    public sealed class PxTechTanxingXinghuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanxing_xinghuo", "炭星·落火", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 7414,
            180f, 124f, 90f, 102f, 2.4f,
            0.34f, 50f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE4CA"), PxColor.Hex("#F5C595"), PxColor.Hex("#E88A44"), PxColor.Hex("#C16931"), PxColor.Hex("#894420"), PxColor.Hex("#4E2613"), PxColor.Hex("#33180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE4CA"), PxColor.Hex("#F4B552"), PxColor.Hex("#E88A44"), PxColor.Hex("#CE5E29") },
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
