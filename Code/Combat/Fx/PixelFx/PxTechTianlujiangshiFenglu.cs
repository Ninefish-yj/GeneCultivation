using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·封路（tq_tianlujiangshi_fenglu）：sprite_045「天炉降世」的控制技。
    /// 母题 Cage#1；炉柱环立成圈，把围住的人封在炉底，无路可穿出这一圈。
    /// </summary>
    public sealed class PxTechTianlujiangshiFenglu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_fenglu", "天炉降世·封路", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 1, 7011,
            252f, 166f, 126f, 138f, 2.6f,
            0.4f, 60f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE8D3"), PxColor.Hex("#FFC191"), PxColor.Hex("#FF6618"), PxColor.Hex("#D05114"), PxColor.Hex("#92360E"), PxColor.Hex("#531E09"), PxColor.Hex("#351407"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE8D3"), PxColor.Hex("#FFA33C"), PxColor.Hex("#FF6618"), PxColor.Hex("#DA4C13") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawTailResidue(p);
        }

        /// <summary>收尾余烬：主母题淡出后，贴地留几点暖色残火，避免末段连续空帧。</summary>
        private void DrawTailResidue(PxPainter p)
        {
            float t = _fx.T;
            if (t < _fx.Dur - 0.14f) return;
            float R = _fx.Radius;
            p.Ellipse(0f, 0.6f, R * 0.28f, R * 0.15f, _fx.Pal[5], 0.85f);
            for (int i = 0; i < 4; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 61) * R * 0.30f;
                float y = -1f - 2f * PxStick.H(_fx.Seed, i, 62);
                p.Dot(x, y, i % 2 == 0 ? _fx.Spark[3] : _fx.Pal[5], 1f);
            }
        }
    }
}
