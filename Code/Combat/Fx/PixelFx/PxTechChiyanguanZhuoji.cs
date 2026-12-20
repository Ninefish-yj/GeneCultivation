using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽焰冠·灼击（tq_chiyanguan_zhuoji）：sprite_030「炽焰冠」的普攻起手。
    /// 母题 Slash#0；冠上灼气随抬手斩落，一记直劈带着白热，碰着的兵刃都发红。
    /// </summary>
    public sealed class PxTechChiyanguanZhuoji : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyanguan_zhuoji", "炽焰冠·灼击", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 4960,
            228f, 150f, 114f, 124f, 1.6f,
            0.36f, 46f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF7DE"), PxColor.Hex("#FFEBB3"), PxColor.Hex("#FFE07A"), PxColor.Hex("#D0A155"), PxColor.Hex("#926736"), PxColor.Hex("#53391F"), PxColor.Hex("#352313"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF7DE"), PxColor.Hex("#FFE06D"), PxColor.Hex("#FFE07A"), PxColor.Hex("#DA8944") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
