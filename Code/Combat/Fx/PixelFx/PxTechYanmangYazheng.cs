using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·压挣（tq_yanmang_yazheng）：sprite_104「炎蟒」的变化技。
    /// 母题 Cage#1；蟒身重重压住腿腰，对方越挣扎缠得越紧，被锁在原地动弹不得，只余胸口一阵阵发烫。
    /// </summary>
    public sealed class PxTechYanmangYazheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_yazheng", "炎蟒·压挣", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 1, 6717,
            204f, 136f, 102f, 112f, 2.6f,
            0.46f, 46f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F5A57B"), PxColor.Hex("#E83E06"), PxColor.Hex("#C13708"), PxColor.Hex("#892607"), PxColor.Hex("#4E1505"), PxColor.Hex("#330F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48F33"), PxColor.Hex("#E83E06"), PxColor.Hex("#CE380A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
