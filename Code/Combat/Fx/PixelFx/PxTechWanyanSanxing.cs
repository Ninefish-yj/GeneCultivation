using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万炎·散星（tq_wanyan_sanxing）：sprite_133「万炎」的普攻起手。
    /// 母题 Projectile#3；一点火意散成万点星火，碎芒破空落向前方，看着轻，沾上皮肉便先烫出白点。
    /// </summary>
    public sealed class PxTechWanyanSanxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wanyan_sanxing", "万炎·散星", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 3, 2427,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 52f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFF4DE"), PxColor.Hex("#FFE4B3"), PxColor.Hex("#FFCC7A"), PxColor.Hex("#D09455"), PxColor.Hex("#925F36"), PxColor.Hex("#53351F"), PxColor.Hex("#352013"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF4DE"), PxColor.Hex("#FFD66D"), PxColor.Hex("#FFCC7A"), PxColor.Hex("#DA7F44") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
