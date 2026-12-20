using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引薪·传道（tq_yinxin_chuandao）：sprite_014「引薪」的普攻起手。
    /// 母题 Wave#0；得了一粒火星便去点第二处，火沿干物一处接一处走，像有人提前替它铺好了来路。
    /// </summary>
    public sealed class PxTechYinxinChuandao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinxin_chuandao", "引薪·传道", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 2889,
            180f, 124f, 90f, 102f, 1.8f,
            0.38f, 42f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFC58A"), PxColor.Hex("#FF8A2A"), PxColor.Hex("#D06920"), PxColor.Hex("#924416"), PxColor.Hex("#53260D"), PxColor.Hex("#351809"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFB545"), PxColor.Hex("#FF8A2A"), PxColor.Hex("#DA5E1C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
