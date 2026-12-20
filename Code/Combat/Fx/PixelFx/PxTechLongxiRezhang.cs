using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·热障（tq_longxi_rezhang）：sprite_119「龙息」的控制技。
    /// 母题 Wall#3；热汽在身前立成一道热屏障，滚烫的雾墙慢慢压过去，来敌脚步被热汽拖滞，一时近不得身。
    /// </summary>
    public sealed class PxTechLongxiRezhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_rezhang", "龙息·热障", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 3, 8742,
            228f, 150f, 114f, 124f, 2.6f,
            0.4f, 54f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFD9BF"), PxColor.Hex("#FFAF7E"), PxColor.Hex("#FF560C"), PxColor.Hex("#D0460C"), PxColor.Hex("#92300A"), PxColor.Hex("#531B07"), PxColor.Hex("#351206"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD9BF"), PxColor.Hex("#FF9B36"), PxColor.Hex("#FF560C"), PxColor.Hex("#DA440D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
