using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回燃·反烧退路（tq_huituran_fanshaolu）：sprite_033「回燃」的特征技。
    /// 母题 Field#2；火顺着退路回头烧回，三重环依次亮起，先前避到侧面的人前后皆被围住。
    /// </summary>
    public sealed class PxTechHuituranFanshaolu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huituran_fanshaolu", "回燃·反烧退路", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 5407,
            228f, 150f, 114f, 124f, 2.6f,
            0.36f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE3C1"), PxColor.Hex("#FFC381"), PxColor.Hex("#FF8614"), PxColor.Hex("#D06611"), PxColor.Hex("#92430D"), PxColor.Hex("#532508"), PxColor.Hex("#351807"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3C1"), PxColor.Hex("#FFB33A"), PxColor.Hex("#FF8614"), PxColor.Hex("#DA5C11") },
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
