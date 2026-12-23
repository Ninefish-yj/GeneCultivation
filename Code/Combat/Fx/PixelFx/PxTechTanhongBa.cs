using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭红·摆圈（tq_tanhong_ba）：sprite_085「炭红」的普攻起手。
    /// 母题 Field#1；一捧炭红围着人摆成一圈，块块暗红火沉，圈里每一脚都踩在烫意上。
    /// </summary>
    public sealed class PxTechTanhongBa : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanhong_ba", "炭红·摆圈", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 4136,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F3B887"), PxColor.Hex("#E26A22"), PxColor.Hex("#BD541B"), PxColor.Hex("#873812"), PxColor.Hex("#4C1F0B"), PxColor.Hex("#321508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F0A541"), PxColor.Hex("#E26A22"), PxColor.Hex("#CB4E18") },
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
