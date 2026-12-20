using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃点·满点爆（tq_randian_mandianbao）：sprite_032「燃点」的终结技。
    /// 母题 Burst#3；热势攒到最满才一并爆开，双响叠着震开，近处都被这一把点燃。
    /// </summary>
    public sealed class PxTechRandianMandianbao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-randian_mandianbao", "燃点·满点爆", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 3, 5340,
            228f, 150f, 114f, 124f, 2.8f,
            0.44f, 52f, 0.75f, 0f, 10,
            new uint[] { PxColor.Hex("#FFEDCD"), PxColor.Hex("#FFD89A"), PxColor.Hex("#FFB850"), PxColor.Hex("#D08739"), PxColor.Hex("#925725"), PxColor.Hex("#533016"), PxColor.Hex("#351E0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCD"), PxColor.Hex("#FFCC58"), PxColor.Hex("#FFB850"), PxColor.Hex("#DA752F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
