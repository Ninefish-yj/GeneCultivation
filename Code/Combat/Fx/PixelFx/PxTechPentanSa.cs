using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 盆炭·撒炭（tq_pentan_sa）：sprite_074「盆炭」的普攻起手。
    /// 母题 Field#5；一盆红炭拨散着泼出去，地上星星点点全是烫人的红点，踩上去就得跳。
    /// </summary>
    public sealed class PxTechPentanSa : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-pentan_sa", "盆炭·撒炭", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2694,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 48f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F5BD8A"), PxColor.Hex("#E8762A"), PxColor.Hex("#C15B20"), PxColor.Hex("#893C16"), PxColor.Hex("#4E220D"), PxColor.Hex("#331609"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F4AB45"), PxColor.Hex("#E8762A"), PxColor.Hex("#CE541C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); DrawTailResidue(p, true); }

        public void Draw(PxPainter p) { _fx.Draw(p); DrawTailResidue(p, false); }

        /// <summary>收尾余烬/暗阶残火：末段贴地留几团暖暗残火，实心画到最后一帧，避免尾帧夹空。</summary>
        private void DrawTailResidue(PxPainter p, bool back)
        {
            float t = _fx.T;
            float dur = _fx.Dur;
            if (t < dur - 0.22f) return;
            float R = _fx.Radius;
            if (back)
            {
                p.Ellipse(0f, 0.8f, R * 0.30f, R * 0.10f, _fx.Pal[6], 1f);
                p.Ellipse(0f, 0.5f, R * 0.18f, R * 0.07f, _fx.Pal[6], 1f);
                return;
            }
            for (int i = 0; i < 5; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 91) * R * 0.36f;
                float y = -1.5f - 3.0f * PxStick.H(_fx.Seed, i, 92);
                uint c = i % 2 == 0 ? _fx.Pal[5] : _fx.Spark[3];
                p.Dot(x, y, c, 1f);
            }
            p.Dot(PxStick.HS(_fx.Seed, 6, 93) * R * 0.22f, -1f, _fx.Pal[6], 1f);
        }
    }
}
