using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热灰·闷烫（tq_rehui_mentang）：sprite_062「热灰」的特征技。
    /// 母题 Field#1；热灰贴皮摊成一片闷烫火池，抖得掉大半，抖不掉那一阵燥，须臾便冷再无余力。
    /// </summary>
    public sealed class PxTechRehuiMentang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rehui_mentang", "热灰·闷烫", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 1224,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 47f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#F4E7D4"), PxColor.Hex("#E8CCA9"), PxColor.Hex("#C99B72"), PxColor.Hex("#AC744F"), PxColor.Hex("#7D4B32"), PxColor.Hex("#472A1D"), PxColor.Hex("#2F1B12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F4E7D4"), PxColor.Hex("#E4BE69"), PxColor.Hex("#C99B72"), PxColor.Hex("#BE6640") },
            1, false);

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
