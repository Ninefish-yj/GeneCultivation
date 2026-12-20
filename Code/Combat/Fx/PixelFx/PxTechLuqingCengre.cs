using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉倾·侧热（tq_luqing_cengre）：sprite_044「炉倾」的普攻起手。
    /// 母题 Wave#3；身子侧倾，一道热浪跟着斜压过来，把近旁的人带得一晃。
    /// </summary>
    public sealed class PxTechLuqingCengre : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luqing_cengre", "炉倾·侧热", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 3, 6852,
            252f, 166f, 126f, 138f, 1.8f,
            0.36f, 52f, 0.5f, 8f, 6,
            new uint[] { PxColor.Hex("#FFE9D1"), PxColor.Hex("#FFC48D"), PxColor.Hex("#FF6E0A"), PxColor.Hex("#D0560B"), PxColor.Hex("#923909"), PxColor.Hex("#532006"), PxColor.Hex("#351506"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9D1"), PxColor.Hex("#FFA735"), PxColor.Hex("#FF6E0A"), PxColor.Hex("#DA500C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
