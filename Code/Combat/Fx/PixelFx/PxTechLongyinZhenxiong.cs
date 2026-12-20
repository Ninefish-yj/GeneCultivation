using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·震胸（tq_longyin_zhenxiong）：sprite_120「龙吟」的普攻起手。
    /// 母题 Roar#0；喉间滚出一声低沉长吟，声浪不响在耳边，直震得对面胸口发闷，心气不稳者先软了腿。
    /// </summary>
    public sealed class PxTechLongyinZhenxiong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_zhenxiong", "龙吟·震胸", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 0, 8790,
            228f, 150f, 114f, 124f, 1.8f,
            0.34f, 48f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FFB184"), PxColor.Hex("#FF5A1A"), PxColor.Hex("#D04915"), PxColor.Hex("#92310F"), PxColor.Hex("#531C0A"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FF9D3D"), PxColor.Hex("#FF5A1A"), PxColor.Hex("#DA4614") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
