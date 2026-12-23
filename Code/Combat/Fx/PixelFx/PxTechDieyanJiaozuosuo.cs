using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 叠焰·焦足锁（tq_dieyan_jiaozuosuo）：sprite_027「叠焰」的控制技。
    /// 母题 Cage#3；脚下火舌缠上脚踝，把人钉在原地，想退也只挣得开半步。
    /// </summary>
    public sealed class PxTechDieyanJiaozuosuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dieyan_jiaozuosuo", "叠焰·焦足锁", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 3, 4623,
            228f, 150f, 114f, 124f, 2.2f,
            0.4f, 52f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFE4C3"), PxColor.Hex("#FFC586"), PxColor.Hex("#FF8A20"), PxColor.Hex("#D06919"), PxColor.Hex("#924412"), PxColor.Hex("#53260B"), PxColor.Hex("#351808"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C3"), PxColor.Hex("#FFB540"), PxColor.Hex("#FF8A20"), PxColor.Hex("#DA5E17") },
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
            if (t < _fx.Dur - 0.12f) return;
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
