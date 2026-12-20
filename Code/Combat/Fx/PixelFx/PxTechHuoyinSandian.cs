using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火引·散点（tq_huoyin_sandian）：sprite_067「火引」的特征技。
    /// 母题 Projectile#3；火引半路散成几粒火点，三颗一簇落向前方，点不着大窑，也成不了大器。
    /// </summary>
    public sealed class PxTechHuoyinSandian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyin_sandian", "火引·散点", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 3, 1837,
            180f, 124f, 90f, 102f, 2.2f,
            0.38f, 52f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFECCF"), PxColor.Hex("#FFD79E"), PxColor.Hex("#FFB45A"), PxColor.Hex("#D0843F"), PxColor.Hex("#925529"), PxColor.Hex("#532F18"), PxColor.Hex("#351E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECCF"), PxColor.Hex("#FFCA5D"), PxColor.Hex("#FFB45A"), PxColor.Hex("#DA7334") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
