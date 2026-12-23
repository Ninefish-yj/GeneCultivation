using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 织焰·走线（tq_zhiyan_zhi）：sprite_092「织焰」的普攻起手。
    /// 母题 BuffAura#3；袖口红线跟着心跳自己生长，一丝丝织进衣料，纹路一圈圈慢慢连成幅面。
    /// </summary>
    public sealed class PxTechZhiyanZhi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhiyan_zhi", "织焰·走线", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 3, 5061,
            204f, 136f, 102f, 112f, 2f,
            0.36f, 48f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F8B886"), PxColor.Hex("#EE6A20"), PxColor.Hex("#C55419"), PxColor.Hex("#8C3812"), PxColor.Hex("#4F1F0B"), PxColor.Hex("#331508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F6A540"), PxColor.Hex("#EE6A20"), PxColor.Hex("#D14E17") },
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
