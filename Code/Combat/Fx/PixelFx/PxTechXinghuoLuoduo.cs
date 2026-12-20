using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 星火·落垛（tq_xinghuo_luoduo）：sprite_061「星火」的特征技。
    /// 母题 Field#0；星火落进草垛摊成一圈小火，沿环火舌细细起伏，风一过亮一下，终究不成燎原。
    /// </summary>
    public sealed class PxTechXinghuoLuoduo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinghuo_luoduo", "星火·落垛", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 1092,
            180f, 124f, 90f, 102f, 2.4f,
            0.34f, 49f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FEEED0"), PxColor.Hex("#FDDCA1"), PxColor.Hex("#FBC060"), PxColor.Hex("#CD8C43"), PxColor.Hex("#915A2B"), PxColor.Hex("#523219"), PxColor.Hex("#351F10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FEEED0"), PxColor.Hex("#FDD060"), PxColor.Hex("#FBC060"), PxColor.Hex("#D87937") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
