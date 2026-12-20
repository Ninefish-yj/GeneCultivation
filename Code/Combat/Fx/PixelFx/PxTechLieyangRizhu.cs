using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烈阳·直射（tq_lieyang_rizhu）：sprite_110「烈阳」的普攻起手。
    /// 母题 Beam#0；身后凝出的小烈阳往前射下一道直光，被照到的皮肉一烫，影子缩到脚底，人睁不开眼也躲不开这束光。
    /// </summary>
    public sealed class PxTechLieyangRizhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lieyang_rizhu", "烈阳·直射", 204, 136, 102, 112, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 7482,
            204f, 136f, 102f, 112f, 1.7f,
            0.36f, 50f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FFD1BD"), PxColor.Hex("#FF9F79"), PxColor.Hex("#FF2E00"), PxColor.Hex("#D02C04"), PxColor.Hex("#922005"), PxColor.Hex("#531204"), PxColor.Hex("#350D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD1BD"), PxColor.Hex("#FF8730"), PxColor.Hex("#FF2E00"), PxColor.Hex("#DA3007") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
