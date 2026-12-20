using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰河·暖生（tq_yanhe_nuansheng）：sprite_129「焰河」的护体技。
    /// 母题 Heal#1；温火收成暖光护住自身，旧伤在暖里慢慢收口，痂起得快，散起来也同样快。
    /// </summary>
    public sealed class PxTechYanheNuansheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhe_nuansheng", "焰河·暖生", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Heal, 1, 2096,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 48f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEBCC"), PxColor.Hex("#FFD499"), PxColor.Hex("#FFAE4E"), PxColor.Hex("#D08038"), PxColor.Hex("#925324"), PxColor.Hex("#532E15"), PxColor.Hex("#351D0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBCC"), PxColor.Hex("#FFC757"), PxColor.Hex("#FFAE4E"), PxColor.Hex("#DA702E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
