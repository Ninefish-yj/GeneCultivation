using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬焰·脆甲（tq_cuiyan_cuijia）：sprite_097「淬焰」的变化技。
    /// 母题 Mark#1；焰线抽走甲片里的韧劲，整块硬甲变得一碰就裂，再受重击时缺口顺着细纹蔓延。
    /// </summary>
    public sealed class PxTechCuiyanCuijia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuiyan_cuijia", "淬焰·脆甲", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 1, 5832,
            204f, 136f, 102f, 112f, 2.2f,
            0.42f, 38f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FAD4BF"), PxColor.Hex("#F5A57D"), PxColor.Hex("#E83E0A"), PxColor.Hex("#C1370B"), PxColor.Hex("#892609"), PxColor.Hex("#4E1506"), PxColor.Hex("#330F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD4BF"), PxColor.Hex("#F48F35"), PxColor.Hex("#E83E0A"), PxColor.Hex("#CE380C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
