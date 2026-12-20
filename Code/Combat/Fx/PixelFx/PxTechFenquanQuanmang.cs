using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚圈·圈芒（tq_fenquan_quanmang）：sprite_035「焚圈」的普攻起手。
    /// 母题 Projectile#4；沿圈甩出弧状火芒，一圈扫过，先把圈边的人逼得再退几步。
    /// </summary>
    public sealed class PxTechFenquanQuanmang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenquan_quanmang", "焚圈·圈芒", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 4, 5640,
            228f, 150f, 114f, 124f, 1.7f,
            0.36f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDFC0"), PxColor.Hex("#FFBC7F"), PxColor.Hex("#FF7410"), PxColor.Hex("#D05A0F"), PxColor.Hex("#923C0B"), PxColor.Hex("#532107"), PxColor.Hex("#351606"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDFC0"), PxColor.Hex("#FFAA38"), PxColor.Hex("#FF7410"), PxColor.Hex("#DA530F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
