using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎薪·踩旺（tq_liaoxin_caiwang）：sprite_015「燎薪」的特征技。
    /// 母题 Field#0；火星路伏在地面，谁从上面过，谁就替这条路把火踩旺，火光顺着足迹一节节拔高。
    /// </summary>
    public sealed class PxTechLiaoxinCaiwang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoxin_caiwang", "燎薪·踩旺", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 3090,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 52f, 0.65f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE1C5"), PxColor.Hex("#FFC08A"), PxColor.Hex("#FF7E2A"), PxColor.Hex("#D06120"), PxColor.Hex("#924016"), PxColor.Hex("#53240D"), PxColor.Hex("#351709"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE1C5"), PxColor.Hex("#FFAF45"), PxColor.Hex("#FF7E2A"), PxColor.Hex("#DA581C") },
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
