using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·天炉（tq_jieyanlinshi_tianlu）：sprite_125「劫炎临世」的终结技。
    /// 母题 Rain#5；天色未变，天炉巨柱轰然压落，大地翻过一页，落定之后赤红劫火缓缓自敛。
    /// </summary>
    public sealed class PxTechJieyanlinshiTianlu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_tianlu", "劫炎临世·天炉", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 5, 1572,
            252f, 166f, 126f, 138f, 3.2f,
            0.5f, 62f, 0.7f, 0f, 12,
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FFB789"), PxColor.Hex("#FF4800"), PxColor.Hex("#D03D04"), PxColor.Hex("#922A05"), PxColor.Hex("#531804"), PxColor.Hex("#351104"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FF9430"), PxColor.Hex("#FF4800"), PxColor.Hex("#DA3D07") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
