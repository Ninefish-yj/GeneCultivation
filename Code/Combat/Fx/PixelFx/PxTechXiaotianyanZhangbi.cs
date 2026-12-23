using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 啸天炎·障壁（tq_xiaotianyan_zhangbi）：sprite_109「啸天炎」的变化技。
    /// 母题 Cage#4；火墙自两侧收拢成壁，把人困在当中，热浪上下封死，耳中轰鸣不绝，一时挣不出这圈火。
    /// </summary>
    public sealed class PxTechXiaotianyanZhangbi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaotianyan_zhangbi", "啸天炎·障壁", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 7438,
            204f, 136f, 102f, 112f, 2.6f,
            0.42f, 58f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD2BE"), PxColor.Hex("#FFA07B"), PxColor.Hex("#FF3206"), PxColor.Hex("#D02F08"), PxColor.Hex("#922107"), PxColor.Hex("#531305"), PxColor.Hex("#350E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD2BE"), PxColor.Hex("#FF8933"), PxColor.Hex("#FF3206"), PxColor.Hex("#DA320A") },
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
            if (t < _fx.Dur - 0.16f) return;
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
