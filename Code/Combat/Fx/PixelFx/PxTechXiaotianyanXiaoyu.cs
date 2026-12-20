using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 啸天炎·啸雨（tq_xiaotianyan_xiaoyu）：sprite_109「啸天炎」的普攻起手。
    /// 母题 Rain#0；啸声先压到高处再倾落下来，疏落火雨砸在身前，燎得衣甲发软，呼吸也被热浪夺过去半口。
    /// </summary>
    public sealed class PxTechXiaotianyanXiaoyu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaotianyan_xiaoyu", "啸天炎·啸雨", 204, 136, 102, 112, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 0, 7279,
            204f, 136f, 102f, 112f, 1.9f,
            0.38f, 56f, 0.7f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FFA47D"), PxColor.Hex("#FF3A0A"), PxColor.Hex("#D0340B"), PxColor.Hex("#922409"), PxColor.Hex("#531506"), PxColor.Hex("#350F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FF8D35"), PxColor.Hex("#FF3A0A"), PxColor.Hex("#DA360C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
