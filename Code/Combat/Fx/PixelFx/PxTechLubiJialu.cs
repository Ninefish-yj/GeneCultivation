using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉壁·夹路（tq_lubi_jialu）：sprite_039「炉壁」的控制技。
    /// 母题 Cage#4；两侧火壁斜斜收拢，把想穿墙而过的人夹在路中间，进退不得。
    /// </summary>
    public sealed class PxTechLubiJialu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lubi_jialu", "炉壁·夹路", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 6274,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 54f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF1DA"), PxColor.Hex("#FFE2B5"), PxColor.Hex("#FFCE90"), PxColor.Hex("#D09663"), PxColor.Hex("#92603E"), PxColor.Hex("#533524"), PxColor.Hex("#352116"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF1DA"), PxColor.Hex("#FFD778"), PxColor.Hex("#FFCE90"), PxColor.Hex("#DA804F") },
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
