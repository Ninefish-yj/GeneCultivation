using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰河·浪涌（tq_yanhe_langyong）：sprite_129「焰河」的终结技。
    /// 母题 Wave#5；焰河暴涨成滔天火浪奔流而下，一池一脉都卷入浪中，它知道前面还有几重门。
    /// </summary>
    public sealed class PxTechYanheLangyong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhe_langyong", "焰河·浪涌", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 5, 2065,
            252f, 166f, 126f, 138f, 3f,
            0.48f, 50f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFCC8C"), PxColor.Hex("#FF9A2E"), PxColor.Hex("#D07322"), PxColor.Hex("#924B17"), PxColor.Hex("#532A0E"), PxColor.Hex("#351A0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFBD47"), PxColor.Hex("#FF9A2E"), PxColor.Hex("#DA661E") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
