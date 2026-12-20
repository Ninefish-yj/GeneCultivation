using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热灰·闷烫（tq_rehui_mentang）：sprite_062「热灰」的特征技。
    /// 母题 Field#1；热灰贴皮摊成一片闷烫火池，抖得掉大半，抖不掉那一阵燥，须臾便冷再无余力。
    /// </summary>
    public sealed class PxTechRehuiMentang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rehui_mentang", "热灰·闷烫", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 1224,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 47f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#F4E7D4"), PxColor.Hex("#E8CCA9"), PxColor.Hex("#C99B72"), PxColor.Hex("#AC744F"), PxColor.Hex("#7D4B32"), PxColor.Hex("#472A1D"), PxColor.Hex("#2F1B12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F4E7D4"), PxColor.Hex("#E4BE69"), PxColor.Hex("#C99B72"), PxColor.Hex("#BE6640") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
