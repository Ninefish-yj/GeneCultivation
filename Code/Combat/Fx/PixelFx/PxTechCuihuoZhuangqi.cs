using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬火·撞汽（tq_cuihuo_zhuangqi）：sprite_096「淬火」的普攻起手。
    /// 母题 Burst#0；冷热在掌缘猛地一撞，炸起一片白汽，汽里夹着细碎火星，先把身前近处燎着。
    /// </summary>
    public sealed class PxTechCuihuoZhuangqi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuihuo_zhuangqi", "淬火·撞汽", 204, 136, 102, 112, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 5664,
            204f, 136f, 102f, 112f, 1.6f,
            0.38f, 40f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FFAF84"), PxColor.Hex("#FF561C"), PxColor.Hex("#D04617"), PxColor.Hex("#923010"), PxColor.Hex("#531B0A"), PxColor.Hex("#351208"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FF9B3E"), PxColor.Hex("#FF561C"), PxColor.Hex("#DA4415") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
