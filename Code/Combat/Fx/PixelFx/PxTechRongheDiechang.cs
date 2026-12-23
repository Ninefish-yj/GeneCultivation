using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔河·叠场（tq_ronghe_diechang）：sprite_018「熔河」的特征技。
    /// 母题 Field#4；赤红河层叠漫过整片地界，脚下一路是滚烫的浆，越往里陷，四周的热压得人越难起身。
    /// </summary>
    public sealed class PxTechRongheDiechang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ronghe_diechang", "熔河·叠场", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 3421,
            204f, 136f, 102f, 112f, 2.8f,
            0.34f, 54f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#FFD8C2"), PxColor.Hex("#FFAC83"), PxColor.Hex("#FF4E18"), PxColor.Hex("#D04114"), PxColor.Hex("#922C0E"), PxColor.Hex("#531909"), PxColor.Hex("#351107"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD8C2"), PxColor.Hex("#FF973C"), PxColor.Hex("#FF4E18"), PxColor.Hex("#DA4013") },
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
