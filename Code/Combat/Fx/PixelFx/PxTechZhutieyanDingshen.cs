using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铸铁焰·钉身（tq_zhutieyan_dingshen）：sprite_098「铸铁焰」的变化技。
    /// 母题 Cage#3；沉焰余势锁在对方腿脚，像铁钉钉住一般，挣扎之间动弹不得，身板先被压得发僵。
    /// </summary>
    public sealed class PxTechZhutieyanDingshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhutieyan_dingshen", "铸铁焰·钉身", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 3, 5945,
            204f, 136f, 102f, 112f, 2.6f,
            0.46f, 44f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FAD2BE"), PxColor.Hex("#F5A07B"), PxColor.Hex("#E83206"), PxColor.Hex("#C12F08"), PxColor.Hex("#892107"), PxColor.Hex("#4E1305"), PxColor.Hex("#330E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD2BE"), PxColor.Hex("#F48933"), PxColor.Hex("#E83206"), PxColor.Hex("#CE320A") },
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
