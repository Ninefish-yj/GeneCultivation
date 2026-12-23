using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火盆·搁盆（tq_huopen_pen）：sprite_073「火盆」的普攻起手。
    /// 母题 Field#1；怀里的热气倒进一只盆里，盆沿腾起一小圈红火，只够围坐两三个人。
    /// </summary>
    public sealed class PxTechHuopenPen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huopen_pen", "火盆·搁盆", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 2596,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F2C18F"), PxColor.Hex("#E08036"), PxColor.Hex("#BB6228"), PxColor.Hex("#86401A"), PxColor.Hex("#4C2410"), PxColor.Hex("#32170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F0B04B"), PxColor.Hex("#E08036"), PxColor.Hex("#CA5922") },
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
