using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟幕·障眼（tq_yanmu_zhang）：sprite_079「烟幕」的特征技。
    /// 母题 Field#4；三层浓烟漫成厚幕，幕里伸手不见指尖，步子在雾里也一寸寸慢下来。
    /// </summary>
    public sealed class PxTechYanmuZhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmu_zhang", "烟幕·障眼", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 3415,
            180f, 124f, 90f, 102f, 3f,
            0.4f, 51f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#D1BEA0"), PxColor.Hex("#927A5E"), PxColor.Hex("#885E42"), PxColor.Hex("#673E2A"), PxColor.Hex("#3B2319"), PxColor.Hex("#281710"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#C8AD5F"), PxColor.Hex("#927A5E"), PxColor.Hex("#A35636") },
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
