using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰轮·辐扫（tq_yanlun_fusao）：sprite_034「焰轮」的普攻起手。
    /// 母题 Slash#5；焰轮贴着身横旋一圈，轮辐扫过之处，近身兵刃与皮肉都被烫了一遍。
    /// </summary>
    public sealed class PxTechYanlunFusao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_fusao", "焰轮·辐扫", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 5, 5524,
            228f, 150f, 114f, 124f, 1.8f,
            0.38f, 52f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE3C3"), PxColor.Hex("#FFC486"), PxColor.Hex("#FF8820"), PxColor.Hex("#D06719"), PxColor.Hex("#924412"), PxColor.Hex("#53260B"), PxColor.Hex("#351808"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3C3"), PxColor.Hex("#FFB440"), PxColor.Hex("#FF8820"), PxColor.Hex("#DA5D17") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
