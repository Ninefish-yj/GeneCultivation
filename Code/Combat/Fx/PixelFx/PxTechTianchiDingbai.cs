using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炽·顶白（tq_tianchi_dingbai）：sprite_117「天炽」的终结技。
    /// 母题 Corona#3；日头贴在背后亮到极处，天顶白闪轰然压下，白到极处再无更亮一层，照过之处一片焦红余烬。
    /// </summary>
    public sealed class PxTechTianchiDingbai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianchi_dingbai", "天炽·顶白", 228, 150, 114, 124, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 3, 8474,
            228f, 150f, 114f, 124f, 3.4f,
            0.5f, 50.877f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FFB58B"), PxColor.Hex("#FF4206"), PxColor.Hex("#D03908"), PxColor.Hex("#922807"), PxColor.Hex("#531605"), PxColor.Hex("#351005"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FF9133"), PxColor.Hex("#FF4206"), PxColor.Hex("#DA3A0A") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
