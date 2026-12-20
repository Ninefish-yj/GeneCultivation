using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫焰·白盘（tq_jieyan_baipan）：sprite_124「劫焰」的终结技。
    /// 母题 Corona#0；一片没有温度的白亮盘轮压落，年月在火里烧成薄灰，烧完这段光阴，这火也就没了柴。
    /// </summary>
    public sealed class PxTechJieyanBaipan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_baipan", "劫焰·白盘", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 0, 1443,
            252f, 166f, 126f, 138f, 3.2f,
            0.5f, 57.018f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FDEDD9"), PxColor.Hex("#FACDA2"), PxColor.Hex("#F08A4A"), PxColor.Hex("#C66935"), PxColor.Hex("#8C4422"), PxColor.Hex("#4F2614"), PxColor.Hex("#34180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FDEDD9"), PxColor.Hex("#F8B555"), PxColor.Hex("#F08A4A"), PxColor.Hex("#D25E2C") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
