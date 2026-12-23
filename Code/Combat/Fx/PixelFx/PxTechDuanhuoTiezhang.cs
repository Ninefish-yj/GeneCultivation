using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 锻火·贴掌（tq_duanhuo_tiezhang）：sprite_095「锻火」的普攻起手。
    /// 母题 Thrust#0；掌心常年在炉边烤出的一层硬热，贴身按下去，只把接触的那一点烧红，不炸不溅。
    /// </summary>
    public sealed class PxTechDuanhuoTiezhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-duanhuo_tiezhang", "锻火·贴掌", 204, 136, 102, 112, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 0, 5494,
            204f, 136f, 102f, 112f, 1.4f,
            0.36f, 36f, 0.45f, 0f, 4,
            new uint[] { PxColor.Hex("#FFDDC5"), PxColor.Hex("#FFB88A"), PxColor.Hex("#FF6A2A"), PxColor.Hex("#D05420"), PxColor.Hex("#923816"), PxColor.Hex("#531F0D"), PxColor.Hex("#351509"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDC5"), PxColor.Hex("#FFA545"), PxColor.Hex("#FF6A2A"), PxColor.Hex("#DA4E1C") },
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
