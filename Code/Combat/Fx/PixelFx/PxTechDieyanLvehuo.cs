using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 叠焰·掠火（tq_dieyan_lvehuo）：sprite_027「叠焰」的普攻起手。
    /// 母题 Projectile#1；指尖撩出一缕掠火，贴着皮肉掠过，先在甲面上烫出一层焦红。
    /// </summary>
    public sealed class PxTechDieyanLvehuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dieyan_lvehuo", "叠焰·掠火", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 4586,
            228f, 150f, 114f, 124f, 1.6f,
            0.36f, 50f, 0.45f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE8C8"), PxColor.Hex("#FFCE91"), PxColor.Hex("#FF9E3A"), PxColor.Hex("#D0762A"), PxColor.Hex("#924C1C"), PxColor.Hex("#532B11"), PxColor.Hex("#351B0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE8C8"), PxColor.Hex("#FFBF4D"), PxColor.Hex("#FF9E3A"), PxColor.Hex("#DA6824") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
