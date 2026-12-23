using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤羽·赤斩（tq_chiyu_chizhan）：sprite_113「赤羽」的普攻起手。
    /// 母题 Slash#0；热血一涌，贴在臂膀的赤羽随手划出一道赤红斩弧，出手带火，擦过的皮肉留下一线发烫的红痕。
    /// </summary>
    public sealed class PxTechChiyuChizhan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyu_chizhan", "赤羽·赤斩", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 7882,
            228f, 150f, 114f, 124f, 1.5f,
            0.34f, 48f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFC58B"), PxColor.Hex("#FF8A2C"), PxColor.Hex("#D06921"), PxColor.Hex("#924416"), PxColor.Hex("#53260E"), PxColor.Hex("#35180A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFB546"), PxColor.Hex("#FF8A2C"), PxColor.Hex("#DA5E1D") },
            2, false);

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
