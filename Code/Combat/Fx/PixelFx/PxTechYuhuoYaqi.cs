using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱火·压气（tq_yuhuo_yaqi）：sprite_020「狱火」的普攻起手。
    /// 母题 Burst#1；一簇压着火气的暗焰拍在对手身上，不烧皮肉，先压他的气力，挨上一拳，人先矮了半截。
    /// </summary>
    public sealed class PxTechYuhuoYaqi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuhuo_yaqi", "狱火·压气", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 3690,
            204f, 136f, 102f, 112f, 1.8f,
            0.4f, 38f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD4C9"), PxColor.Hex("#FFA491"), PxColor.Hex("#FF3B39"), PxColor.Hex("#D0352B"), PxColor.Hex("#92251C"), PxColor.Hex("#531511"), PxColor.Hex("#350F0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4C9"), PxColor.Hex("#FF8E4C"), PxColor.Hex("#FF3B39"), PxColor.Hex("#DA3624") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
