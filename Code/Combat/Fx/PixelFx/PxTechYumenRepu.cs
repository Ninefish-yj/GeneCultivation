using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱门·热扑（tq_yumen_repu）：sprite_023「狱门」的特征技。
    /// 母题 Wall#3；狱门朝前敞开，压人的热气成股涌出，扑面灼得人睁不开眼，被逼得连连后退，阵脚大乱。
    /// </summary>
    public sealed class PxTechYumenRepu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yumen_repu", "狱门·热扑", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 3, 4144,
            204f, 136f, 102f, 112f, 2.8f,
            0.36f, 52f, 0.55f, 0f, 9,
            new uint[] { PxColor.Hex("#FFD4C0"), PxColor.Hex("#FFA47F"), PxColor.Hex("#FF3A10"), PxColor.Hex("#D0340F"), PxColor.Hex("#92240B"), PxColor.Hex("#531507"), PxColor.Hex("#350F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4C0"), PxColor.Hex("#FF8D38"), PxColor.Hex("#FF3A10"), PxColor.Hex("#DA360F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
