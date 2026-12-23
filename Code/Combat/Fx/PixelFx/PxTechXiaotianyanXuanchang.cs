using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 啸天炎·旋场（tq_xiaotianyan_xuanchang）：sprite_109「啸天炎」的特征技。
    /// 母题 Field#3；压下的热浪在身前卷成一片旋涡场，热汽贴着地皮打转，站在圈里的人衣甲发烫、喘不上气。
    /// </summary>
    public sealed class PxTechXiaotianyanXuanchang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaotianyan_xuanchang", "啸天炎·旋场", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 3, 7368,
            204f, 136f, 102f, 112f, 3f,
            0.4f, 60f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD6C1"), PxColor.Hex("#FFA981"), PxColor.Hex("#FF4614"), PxColor.Hex("#D03C11"), PxColor.Hex("#92290D"), PxColor.Hex("#531708"), PxColor.Hex("#351007"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD6C1"), PxColor.Hex("#FF933A"), PxColor.Hex("#FF4614"), PxColor.Hex("#DA3C11") },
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
