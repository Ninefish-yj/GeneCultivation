using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·滞水（tq_luchao_zhoushui）：sprite_041「炉潮」的控制技。
    /// 母题 Wave#2；贴地波纹一层层漫开，热气裹住腿脚，越挣越觉迟重难行。
    /// </summary>
    public sealed class PxTechLuchaoZhoushui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_zhoushui", "炉潮·滞水", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 2, 6470,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 56f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFEACB"), PxColor.Hex("#FFD297"), PxColor.Hex("#FFA848"), PxColor.Hex("#D07C34"), PxColor.Hex("#925022"), PxColor.Hex("#532D14"), PxColor.Hex("#351C0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEACB"), PxColor.Hex("#FFC454"), PxColor.Hex("#FFA848"), PxColor.Hex("#DA6D2B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
