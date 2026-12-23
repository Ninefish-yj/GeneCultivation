using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 豆焰·缠身（tq_douyan_chanshen）：sprite_025「豆焰」的控制技。
    /// 母题 Chain#1；豆焰绕着人身子缠上几圈，沾住衣袖不放，想甩开它，它便跟着往伤口与裂缝里钻。
    /// </summary>
    public sealed class PxTechDouyanChanshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-douyan_chanshen", "豆焰·缠身", 228, 150, 114, 124, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 4363,
            228f, 150f, 114f, 124f, 2.3f,
            0.42f, 38f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF3D3"), PxColor.Hex("#FFE6A6"), PxColor.Hex("#FFD86D"), PxColor.Hex("#D09C4C"), PxColor.Hex("#926430"), PxColor.Hex("#53371C"), PxColor.Hex("#352211"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D3"), PxColor.Hex("#FFDC66"), PxColor.Hex("#FFD86D"), PxColor.Hex("#DA853E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 贴地暗过渡：全程一小圈暖灰焦迹，微增中位密度（不改主缠索画法）
            p.Ellipse(0f, 0.6f, _fx.Radius * 0.23f, _fx.Radius * 0.14f, _fx.Pal[5], 0.7f);
        }
    }
}
