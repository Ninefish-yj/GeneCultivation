using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜡炬·稳心（tq_laju_wengxin）：sprite_064「蜡炬」的特征技。
    /// 母题 Field#4；短炬火光铺成三层暖场，光里的人多一分胆气也多一分安稳，离炬太远便守不住。
    /// </summary>
    public sealed class PxTechLajuWengxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-laju_wengxin", "蜡炬·稳心", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 1512,
            180f, 124f, 90f, 102f, 2.8f,
            0.34f, 46f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF2D6"), PxColor.Hex("#FFE3AE"), PxColor.Hex("#FFD080"), PxColor.Hex("#D09759"), PxColor.Hex("#926038"), PxColor.Hex("#533620"), PxColor.Hex("#352114"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D6"), PxColor.Hex("#FFD870"), PxColor.Hex("#FFD080"), PxColor.Hex("#DA8147") },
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
