using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃点·爆芒（tq_randian_baomang）：sprite_032「燃点」的普攻起手。
    /// 母题 Projectile#2；顺手甩出一枚热弹，未及近身便炸开一蓬亮芒，把周围都点到最易燃。
    /// </summary>
    public sealed class PxTechRandianBaomang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-randian_baomang", "燃点·爆芒", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 2, 5281,
            228f, 150f, 114f, 124f, 1.5f,
            0.36f, 44f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFEAC6"), PxColor.Hex("#FFD28D"), PxColor.Hex("#FFA830"), PxColor.Hex("#D07C24"), PxColor.Hex("#925018"), PxColor.Hex("#532D0E"), PxColor.Hex("#351C0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEAC6"), PxColor.Hex("#FFC448"), PxColor.Hex("#FFA830"), PxColor.Hex("#DA6D1F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
