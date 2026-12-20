using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭星·落火（tq_tanxing_xinghuo）：sprite_048「炭星」的特征技。
    /// 母题 Field#1；炭星落在干草枯叶间摊开一小片火池，够点着引火之物，风一过才舍得亮起来。
    /// </summary>
    public sealed class PxTechTanxingXinghuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanxing_xinghuo", "炭星·落火", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 7414,
            180f, 124f, 90f, 102f, 2.4f,
            0.34f, 50f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE4CA"), PxColor.Hex("#F5C595"), PxColor.Hex("#E88A44"), PxColor.Hex("#C16931"), PxColor.Hex("#894420"), PxColor.Hex("#4E2613"), PxColor.Hex("#33180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE4CA"), PxColor.Hex("#F4B552"), PxColor.Hex("#E88A44"), PxColor.Hex("#CE5E29") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
