using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽幕·掠幕（tq_chimu_lvemu）：sprite_029「炽幕」的普攻起手。
    /// 母题 Projectile#3；火幕未起，先甩三枚弹星掠向对面，擦着幕边先燎一层皮毛。
    /// </summary>
    public sealed class PxTechChimuLvemu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimu_lvemu", "炽幕·掠幕", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 3, 4801,
            228f, 150f, 114f, 124f, 1.7f,
            0.36f, 54f, 0.7f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C3"), PxColor.Hex("#FFBE86"), PxColor.Hex("#FF7A20"), PxColor.Hex("#D05E19"), PxColor.Hex("#923E12"), PxColor.Hex("#53230B"), PxColor.Hex("#351708"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C3"), PxColor.Hex("#FFAD40"), PxColor.Hex("#FF7A20"), PxColor.Hex("#DA5617") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
