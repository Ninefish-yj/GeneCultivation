using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 枷焰·收枷（tq_jiaxian_shousuo）：sprite_021「枷焰」的特征技。
    /// 母题 Cage#0；火环一寸寸收紧，圈里的人退不出也躲不开，只能站着看火枷一点点勒紧，身位再挪不得。
    /// </summary>
    public sealed class PxTechJiaxianShousuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaxian_shousuo", "枷焰·收枷", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 3840,
            204f, 136f, 102f, 112f, 2.6f,
            0.38f, 46f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFDBC5"), PxColor.Hex("#FFB38A"), PxColor.Hex("#FF5F2A"), PxColor.Hex("#D04C20"), PxColor.Hex("#923316"), PxColor.Hex("#531D0D"), PxColor.Hex("#351309"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBC5"), PxColor.Hex("#FFA045"), PxColor.Hex("#FF5F2A"), PxColor.Hex("#DA481C") },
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
            if (t < _fx.Dur - 0.12f) return;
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
