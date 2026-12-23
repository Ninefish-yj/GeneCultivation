using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·叠场（tq_jiehui_diechang）：sprite_123「劫灰」的特征技。
    /// 母题 Field#4；热意摊成三层叠场，灰薄一层压一层，地上的人像过了许多年，旧皮旧甲一同崩离。
    /// </summary>
    public sealed class PxTechJiehuiDiechang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_diechang", "劫灰·叠场", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 1175,
            252f, 166f, 126f, 138f, 2.8f,
            0.38f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#F7EDDC"), PxColor.Hex("#EACDAD"), PxColor.Hex("#C08A6A"), PxColor.Hex("#A6694A"), PxColor.Hex("#79442F"), PxColor.Hex("#45261B"), PxColor.Hex("#2E1811"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7EDDC"), PxColor.Hex("#E0B565"), PxColor.Hex("#C08A6A"), PxColor.Hex("#BA5E3C") },
            1, false);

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
