using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狼烟·裹身（tq_langyan_man）：sprite_076「狼烟」的特征技。
    /// 母题 Field#3；黑烟顺着沟渠漫开，把人裹在烟团里看不清前路，散得慢，一时也挣不出去。
    /// </summary>
    public sealed class PxTechLangyanMan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-langyan_man", "狼烟·裹身", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 3, 3066,
            180f, 124f, 90f, 102f, 3f,
            0.42f, 54f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#D5BB97"), PxColor.Hex("#9C7248"), PxColor.Hex("#8E5934"), PxColor.Hex("#6B3B22"), PxColor.Hex("#3D2114"), PxColor.Hex("#2A160D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#CEA954"), PxColor.Hex("#9C7248"), PxColor.Hex("#A8522B") },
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
