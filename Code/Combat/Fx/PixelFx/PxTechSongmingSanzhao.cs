using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 松明·环照（tq_songming_sanzhao）：sprite_050「松明」的特征技。
    /// 母题 Field#0；掌心松脂一爆，黑夜里亮开一圈黄光沿环火舌起伏，举久了烧的是自己的手臂。
    /// </summary>
    public sealed class PxTechSongmingSanzhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-songming_sanzhao", "松明·环照", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 7632,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 48f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FCEBCE"), PxColor.Hex("#FAD59C"), PxColor.Hex("#F2B055"), PxColor.Hex("#C7823C"), PxColor.Hex("#8D5427"), PxColor.Hex("#502F17"), PxColor.Hex("#341D0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEBCE"), PxColor.Hex("#F8C85A"), PxColor.Hex("#F2B055"), PxColor.Hex("#D37132") },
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
