using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 闷炭·压盖（tq_mentan_mengai）：sprite_066「闷炭」的普攻起手。
    /// 母题 Field#2；炭压上盖，火全被闷在下面，三重热环压着烟气越积越浓，只等盖子一掀。
    /// </summary>
    public sealed class PxTechMentanMengai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mentan_mengai", "闷炭·压盖", 180, 124, 90, 102, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 1682,
            180f, 124f, 90f, 102f, 2f,
            0.34f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#F7E0C6"), PxColor.Hex("#EDBE8C"), PxColor.Hex("#D57A2E"), PxColor.Hex("#B45E22"), PxColor.Hex("#823E17"), PxColor.Hex("#49230E"), PxColor.Hex("#30170A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E0C6"), PxColor.Hex("#EAAD47"), PxColor.Hex("#D57A2E"), PxColor.Hex("#C4561E") },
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
