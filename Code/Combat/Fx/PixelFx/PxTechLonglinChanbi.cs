using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·缠臂（tq_longlin_chanbi）：sprite_118「龙鳞」的控制技。
    /// 母题 Chain#2；鳞缝透出的热汽缠上对方手臂，一截截收紧，赤鳞贴住对方腕骨，人被这股热意拽得挪不开手。
    /// </summary>
    public sealed class PxTechLonglinChanbi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_chanbi", "龙鳞·缠臂", 228, 150, 114, 124, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 8573,
            228f, 150f, 114f, 124f, 2.3f,
            0.4f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDFC3"), PxColor.Hex("#FFBB86"), PxColor.Hex("#FF7220"), PxColor.Hex("#D05919"), PxColor.Hex("#923B12"), PxColor.Hex("#53210B"), PxColor.Hex("#351608"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDFC3"), PxColor.Hex("#FFA940"), PxColor.Hex("#FF7220"), PxColor.Hex("#DA5217") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
