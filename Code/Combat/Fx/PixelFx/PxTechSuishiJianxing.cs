using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燧石·溅星（tq_suishi_jianxing）：sprite_013「燧石」的普攻起手。
    /// 母题 Projectile#1；两指一错溅出一粒火星，直取衣角与伤口，火不大，却专往缝里钻，沾着就燃。
    /// </summary>
    public sealed class PxTechSuishiJianxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-suishi_jianxing", "燧石·溅星", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 2741,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 36f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFECBD"), PxColor.Hex("#FFD679"), PxColor.Hex("#FFB300"), PxColor.Hex("#D08404"), PxColor.Hex("#925505"), PxColor.Hex("#532F04"), PxColor.Hex("#351D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECBD"), PxColor.Hex("#FFCA30"), PxColor.Hex("#FFB300"), PxColor.Hex("#DA7207") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
