using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃躯·踏土（tq_ranqu_tatu）：sprite_101「燃躯」的特征技。
    /// 母题 Field#1；燃着的躯壳一步步踩过去，身后留下两道焦黑脚印，脚边一小片土被烤成卷曲的灰。
    /// </summary>
    public sealed class PxTechRanquTatu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranqu_tatu", "燃躯·踏土", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 6333,
            204f, 136f, 102f, 112f, 3f,
            0.44f, 56f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FFAE83"), PxColor.Hex("#FF5418"), PxColor.Hex("#D04514"), PxColor.Hex("#922F0E"), PxColor.Hex("#531A09"), PxColor.Hex("#351207"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FF9A3C"), PxColor.Hex("#FF5418"), PxColor.Hex("#DA4313") },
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
