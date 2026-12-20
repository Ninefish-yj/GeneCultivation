using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 旋焰·旋刃（tq_xuanyan_xuanren）：sprite_028「旋焰」的普攻起手。
    /// 母题 Slash#3；随手旋出两道焰刃，跟着涡势左右交错，近身上下都被燎到。
    /// </summary>
    public sealed class PxTechXuanyanXuanren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xuanyan_xuanren", "旋焰·旋刃", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 3, 4740,
            228f, 150f, 114f, 124f, 1.7f,
            0.36f, 52f, 0.5f, 6f, 6,
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFC589"), PxColor.Hex("#FF8A28"), PxColor.Hex("#D0691E"), PxColor.Hex("#924415"), PxColor.Hex("#53260D"), PxColor.Hex("#351809"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFB544"), PxColor.Hex("#FF8A28"), PxColor.Hex("#DA5E1B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
