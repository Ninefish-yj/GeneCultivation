using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 薪屑·攥星（tq_xinxie_zuanxing）：sprite_058「薪屑」的普攻起手。
    /// 母题 Projectile#3；柴屑在掌心一攥攥出火星子，散成三颗细点弹出去，细小扎人，落在衣缝里。
    /// </summary>
    public sealed class PxTechXinxieZuanxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinxie_zuanxing", "薪屑·攥星", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 3, 8672,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 48f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE7CE"), PxColor.Hex("#F4CC9C"), PxColor.Hex("#E59B55"), PxColor.Hex("#BF743C"), PxColor.Hex("#884B27"), PxColor.Hex("#4D2A17"), PxColor.Hex("#321B0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE7CE"), PxColor.Hex("#F2BE5A"), PxColor.Hex("#E59B55"), PxColor.Hex("#CC6632") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
