using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·镇足（tq_longyin_zhenzu）：sprite_120「龙吟」的控制技。
    /// 母题 Cage#2；一声沉啸压落，四面如笼顶合围，脚步钉在原地抬不起，只觉胸口那口气越压越沉。
    /// </summary>
    public sealed class PxTechLongyinZhenzu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_zhenzu", "龙吟·镇足", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 2, 8822,
            228f, 150f, 114f, 124f, 2.4f,
            0.42f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F5A57B"), PxColor.Hex("#E83E06"), PxColor.Hex("#C13708"), PxColor.Hex("#892607"), PxColor.Hex("#4E1505"), PxColor.Hex("#330F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48F33"), PxColor.Hex("#E83E06"), PxColor.Hex("#CE380A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
