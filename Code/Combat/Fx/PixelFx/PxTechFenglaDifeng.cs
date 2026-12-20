using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜂蜡·避风（tq_fengla_difeng）：sprite_063「蜂蜡」的特征技。
    /// 母题 Shield#3；软蜡揉开抹在手背，旋环屏障护住周身，抵得住小火，蜡一硬暖也就停了。
    /// </summary>
    public sealed class PxTechFenglaDifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengla_difeng", "蜂蜡·避风", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 3, 1296,
            180f, 124f, 90f, 102f, 2.6f,
            0.38f, 43f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FDEFD2"), PxColor.Hex("#FBDEA5"), PxColor.Hex("#F6C46A"), PxColor.Hex("#CA8F4A"), PxColor.Hex("#8F5C2F"), PxColor.Hex("#51331B"), PxColor.Hex("#341F11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FDEFD2"), PxColor.Hex("#FAD265"), PxColor.Hex("#F6C46A"), PxColor.Hex("#D57B3C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
