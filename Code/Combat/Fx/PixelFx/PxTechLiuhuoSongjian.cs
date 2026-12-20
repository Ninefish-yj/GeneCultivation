using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流火·游缝（tq_liuhuo_songjian）：sprite_017「流火」的特征技。
    /// 母题 Beam#4；赤线在甲缝之间来回游走，专挑接缝与裂处钻，凡它走过的地方，甲片先失了刚性。
    /// </summary>
    public sealed class PxTechLiuhuoSongjian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liuhuo_songjian", "流火·游缝", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 4, 3346,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 42f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FFB186"), PxColor.Hex("#FF5A20"), PxColor.Hex("#D04919"), PxColor.Hex("#923112"), PxColor.Hex("#531C0B"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FF9D40"), PxColor.Hex("#FF5A20"), PxColor.Hex("#DA4617") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
