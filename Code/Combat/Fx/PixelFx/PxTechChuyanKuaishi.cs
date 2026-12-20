using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·快矢（tq_chuyan_kuaishi）：sprite_127「初炎」的普攻起手。
    /// 母题 Projectile#1；掌心初炎化成一道快直金焰送出，不烈却极纯，落点干净，只在衣上留一颗火核。
    /// </summary>
    public sealed class PxTechChuyanKuaishi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_kuaishi", "初炎·快矢", 252, 166, 126, 138, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 1668,
            252f, 166f, 126f, 138f, 1.5f,
            0.36f, 46f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFE6B2"), PxColor.Hex("#FFD888"), PxColor.Hex("#D09C5E"), PxColor.Hex("#92643B"), PxColor.Hex("#533722"), PxColor.Hex("#352215"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFDC74"), PxColor.Hex("#FFD888"), PxColor.Hex("#DA854B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
