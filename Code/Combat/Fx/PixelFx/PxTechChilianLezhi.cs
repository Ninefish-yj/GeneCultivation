using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤练·勒滞（tq_chilian_lezhi）：sprite_103「赤练」的变化技。
    /// 母题 Mark#5；赤练勒紧一圈，箍得对方身形发沉，步子像被绳子牵着，想快也快不起来。
    /// </summary>
    public sealed class PxTechChilianLezhi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chilian_lezhi", "赤练·勒滞", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 5, 6618,
            204f, 136f, 102f, 112f, 2.2f,
            0.44f, 38f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FAD7BF"), PxColor.Hex("#F5AA7E"), PxColor.Hex("#E84A0C"), PxColor.Hex("#C13E0C"), PxColor.Hex("#892B0A"), PxColor.Hex("#4E1807"), PxColor.Hex("#331106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD7BF"), PxColor.Hex("#F49536"), PxColor.Hex("#E84A0C"), PxColor.Hex("#CE3E0D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
