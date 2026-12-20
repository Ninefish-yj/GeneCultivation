using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·息雾（tq_longxi_xixi）：sprite_119「龙息」的特征技。
    /// 母题 Field#1；长息缓缓罩下一片滚烫雾池，热汽贴着地皮铺开，雾中之人衣甲渐烫，火气慢慢舔上皮肉。
    /// </summary>
    public sealed class PxTechLongxiXixi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_xixi", "龙息·息雾", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 8630,
            228f, 150f, 114f, 124f, 3f,
            0.38f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFB986"), PxColor.Hex("#FF6C20"), PxColor.Hex("#D05519"), PxColor.Hex("#923812"), PxColor.Hex("#53200B"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFA640"), PxColor.Hex("#FF6C20"), PxColor.Hex("#DA4F17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
