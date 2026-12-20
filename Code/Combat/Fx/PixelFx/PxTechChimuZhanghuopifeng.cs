using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽幕·障火披风（tq_chimu_zhanghuopifeng）：sprite_029「炽幕」的护体技。
    /// 母题 Shield#2；把炽幕余焰收作一件回旋披风贴在身外，替人挡下迎面扑来的火舌。
    /// </summary>
    public sealed class PxTechChimuZhanghuopifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimu_zhanghuopifeng", "炽幕·障火披风", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 2, 4987,
            228f, 150f, 114f, 124f, 2.4f,
            0.36f, 48f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFC58D"), PxColor.Hex("#FF8A30"), PxColor.Hex("#D06924"), PxColor.Hex("#924418"), PxColor.Hex("#53260E"), PxColor.Hex("#35180A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C6"), PxColor.Hex("#FFB548"), PxColor.Hex("#FF8A30"), PxColor.Hex("#DA5E1F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
