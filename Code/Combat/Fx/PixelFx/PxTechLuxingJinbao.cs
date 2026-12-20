using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·烬爆（tq_luxing_jinbao）：sprite_038「炉星」的终结技。
    /// 母题 Burst#1；掌心火星骤然爆开，一圈暗金余烬朝外荡开，近者衣甲先卷。
    /// </summary>
    public sealed class PxTechLuxingJinbao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_jinbao", "炉星·烬爆", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 6172,
            252f, 166f, 126f, 138f, 2.4f,
            0.46f, 53f, 0.9f, 0f, 9,
            new uint[] { PxColor.Hex("#FFEDD0"), PxColor.Hex("#FFD8A1"), PxColor.Hex("#FFB860"), PxColor.Hex("#D08743"), PxColor.Hex("#92572B"), PxColor.Hex("#533019"), PxColor.Hex("#351E10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDD0"), PxColor.Hex("#FFCC60"), PxColor.Hex("#FFB860"), PxColor.Hex("#DA7537") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
