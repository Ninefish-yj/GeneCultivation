using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狼烟·裹身（tq_langyan_man）：sprite_076「狼烟」的特征技。
    /// 母题 Field#3；黑烟顺着沟渠漫开，把人裹在烟团里看不清前路，散得慢，一时也挣不出去。
    /// </summary>
    public sealed class PxTechLangyanMan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-langyan_man", "狼烟·裹身", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 3, 3066,
            180f, 124f, 90f, 102f, 3f,
            0.42f, 54f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#D5BB97"), PxColor.Hex("#9C7248"), PxColor.Hex("#8E5934"), PxColor.Hex("#6B3B22"), PxColor.Hex("#3D2114"), PxColor.Hex("#2A160D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#CEA954"), PxColor.Hex("#9C7248"), PxColor.Hex("#A8522B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
