using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 振羽·环障（tq_zhenyu_huanzhang）：sprite_112「振羽」的护体技。
    /// 母题 Shield#3；热光在身外旋成一圈环障，近身的寒气撞上去便散，翅虽未成，三尺之内尚挡得住风。
    /// </summary>
    public sealed class PxTechZhenyuHuanzhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhenyu_huanzhang", "振羽·环障", 228, 150, 114, 124, 2.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 3, 7785,
            228f, 150f, 114f, 124f, 2.9f,
            0.34f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFD89D"), PxColor.Hex("#FFB856"), PxColor.Hex("#D0873D"), PxColor.Hex("#925727"), PxColor.Hex("#533017"), PxColor.Hex("#351E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFCC5B"), PxColor.Hex("#FFB856"), PxColor.Hex("#DA7532") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
