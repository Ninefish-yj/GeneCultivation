using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽幕·封门墙（tq_chimu_fengmenqiang）：sprite_029「炽幕」的控制技。
    /// 母题 Wall#4；火墙顺着去路合拢成环，把出口封死，踏入的人只觉得四面都热。
    /// </summary>
    public sealed class PxTechChimuFengmenqiang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimu_fengmenqiang", "炽幕·封门墙", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 4, 4943,
            228f, 150f, 114f, 124f, 2.4f,
            0.4f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFDBBD"), PxColor.Hex("#FFB479"), PxColor.Hex("#FF6000"), PxColor.Hex("#D04D04"), PxColor.Hex("#923405"), PxColor.Hex("#531D04"), PxColor.Hex("#351304"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBBD"), PxColor.Hex("#FFA030"), PxColor.Hex("#FF6000"), PxColor.Hex("#DA4907") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
