using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·直碾（tq_chimang_zhinian）：sprite_105「炽蟒」的普攻起手。
    /// 母题 Wave#5；白亮的巨物横过田野，只沿一个方向直线碾出，麦子还没碰着，被碾过的地面先焦了一片。
    /// </summary>
    public sealed class PxTechChimangZhinian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_zhinian", "炽蟒·直碾", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 5, 6765,
            204f, 136f, 102f, 112f, 2f,
            0.4f, 50f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD3BE"), PxColor.Hex("#FFA37B"), PxColor.Hex("#FF3806"), PxColor.Hex("#D03308"), PxColor.Hex("#922407"), PxColor.Hex("#531405"), PxColor.Hex("#350F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD3BE"), PxColor.Hex("#FF8C33"), PxColor.Hex("#FF3806"), PxColor.Hex("#DA350A") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
