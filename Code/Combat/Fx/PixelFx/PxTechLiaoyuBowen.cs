using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎宇·波纹（tq_liaoyu_bowen）：sprite_128「燎宇」的普攻起手。
    /// 母题 Wave#2；初炎抬头往檐上长，一道热波贴着地皮荡开，走过的地方瓦面一片片先温了起来。
    /// </summary>
    public sealed class PxTechLiaoyuBowen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoyu_bowen", "燎宇·波纹", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 2, 1827,
            252f, 166f, 126f, 138f, 1.8f,
            0.34f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEFCF"), PxColor.Hex("#FFDD9E"), PxColor.Hex("#FFC25A"), PxColor.Hex("#D08E3F"), PxColor.Hex("#925B29"), PxColor.Hex("#533218"), PxColor.Hex("#351F0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFCF"), PxColor.Hex("#FFD15D"), PxColor.Hex("#FFC25A"), PxColor.Hex("#DA7A34") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
