using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·封柱（tq_huofenglin_fengzhu）：sprite_116「火凤临」的控制技。
    /// 母题 Cage#0；火柱自地面四柱拔起顶环合拢，把来敌困在火阵当中，热浪上下封死，一时挣不出这片火圈。
    /// </summary>
    public sealed class PxTechHuofenglinFengzhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengzhu", "火凤临·封柱", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 8355,
            228f, 150f, 114f, 124f, 2.6f,
            0.42f, 58f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FFB589"), PxColor.Hex("#FF4200"), PxColor.Hex("#D03904"), PxColor.Hex("#922805"), PxColor.Hex("#531604"), PxColor.Hex("#351004"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4D0"), PxColor.Hex("#FF9130"), PxColor.Hex("#FF4200"), PxColor.Hex("#DA3A07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
