using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰啸·环啸（tq_yanshao_huanxiao）：sprite_107「焰啸」的特征技。
    /// 母题 Roar#1；张口一声环形长啸裹着火星荡开，四周气浪来回撞，人被震得脚步发虚，一时提不起力。
    /// </summary>
    public sealed class PxTechYanshaoHuanxiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanshao_huanxiao", "焰啸·环啸", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 1, 7128,
            204f, 136f, 102f, 112f, 2.6f,
            0.34f, 56f, 0.8f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE0C6"), PxColor.Hex("#FFBE8D"), PxColor.Hex("#FF7A30"), PxColor.Hex("#D05E24"), PxColor.Hex("#923E18"), PxColor.Hex("#53230E"), PxColor.Hex("#35170A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C6"), PxColor.Hex("#FFAD48"), PxColor.Hex("#FF7A30"), PxColor.Hex("#DA561F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
