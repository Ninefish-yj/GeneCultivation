using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·月波（tq_luchao_yuebo）：sprite_041「炉潮」的普攻起手。
    /// 母题 Wave#0；一波热潮从炉底翻出，月牙般贴着地推过去，近者先被顶得一晃。
    /// </summary>
    public sealed class PxTechLuchaoYuebo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_yuebo", "炉潮·月波", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 6461,
            252f, 166f, 126f, 138f, 1.8f,
            0.36f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE6C7"), PxColor.Hex("#FFCB8E"), PxColor.Hex("#FF9832"), PxColor.Hex("#D07225"), PxColor.Hex("#924A19"), PxColor.Hex("#53290F"), PxColor.Hex("#351A0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6C7"), PxColor.Hex("#FFBC49"), PxColor.Hex("#FF9832"), PxColor.Hex("#DA6520") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
