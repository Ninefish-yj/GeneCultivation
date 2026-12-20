using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火浣衣·灼襟（tq_huohuanyi_zhuojin）：sprite_094「火浣衣」的变化技。
    /// 母题 Mark#0；袍焰自缝里外翻，贴着近身的皮肉灼出一层虚弱，衣角被风燎出一道白痕。
    /// </summary>
    public sealed class PxTechHuohuanyiZhuojin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huohuanyi_zhuojin", "火浣衣·灼襟", 204, 136, 102, 112, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 0, 5413,
            204f, 136f, 102f, 112f, 2.3f,
            0.42f, 42f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F5A57B"), PxColor.Hex("#E83E06"), PxColor.Hex("#C13708"), PxColor.Hex("#892607"), PxColor.Hex("#4E1505"), PxColor.Hex("#330F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48F33"), PxColor.Hex("#E83E06"), PxColor.Hex("#CE380A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
