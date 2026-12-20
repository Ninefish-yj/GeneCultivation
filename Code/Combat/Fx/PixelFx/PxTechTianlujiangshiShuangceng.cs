using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·双层（tq_tianlujiangshi_shuangceng）：sprite_045「天炉降世」的护体技。
    /// 母题 Shield#4；炉壁热壳分两层贴到身外，把炉内灼人的热气隔在壳外。
    /// </summary>
    public sealed class PxTechTianlujiangshiShuangceng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_shuangceng", "天炉降世·双层", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 4, 7016,
            252f, 166f, 126f, 138f, 3f,
            0.36f, 54f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FFB289"), PxColor.Hex("#FF3A00"), PxColor.Hex("#D03404"), PxColor.Hex("#922405"), PxColor.Hex("#531504"), PxColor.Hex("#350F04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3D0"), PxColor.Hex("#FF8D30"), PxColor.Hex("#FF3A00"), PxColor.Hex("#DA3607") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
