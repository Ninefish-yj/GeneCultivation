using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶膛·火舌（tq_zhaotang_huoshe）：sprite_070「灶膛」的特征技。
    /// 母题 Field#5；灶膛火舌从膛口横卷而出，裂网喷口贴地蔓延，院墙之外，就只余烟了。
    /// </summary>
    public sealed class PxTechZhaotangHuoshe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhaotang_huoshe", "灶膛·火舌", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2268,
            180f, 124f, 90f, 102f, 3f,
            0.38f, 48f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FEE6CB"), PxColor.Hex("#FCCA96"), PxColor.Hex("#F89646"), PxColor.Hex("#CB7132"), PxColor.Hex("#904921"), PxColor.Hex("#512913"), PxColor.Hex("#351A0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FEE6CB"), PxColor.Hex("#FCBB53"), PxColor.Hex("#F89646"), PxColor.Hex("#D6642A") },
            3, false);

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
