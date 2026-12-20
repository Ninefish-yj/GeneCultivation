using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔滴·沉甲（tq_rongdi_chenjia）：sprite_016「熔滴」的特征技。
    /// 母题 Mark#2；熔滴贴住甲片缓缓沉落，甲面先塌下去一个凹点，热度顺着缝往里钻，护住的地方先软。
    /// </summary>
    public sealed class PxTechRongdiChenjia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongdi_chenjia", "熔滴·沉甲", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 3223,
            204f, 136f, 102f, 112f, 2.2f,
            0.4f, 34f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDDC6"), PxColor.Hex("#FFB88C"), PxColor.Hex("#FF6A2F"), PxColor.Hex("#D05423"), PxColor.Hex("#923818"), PxColor.Hex("#531F0E"), PxColor.Hex("#35150A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDC6"), PxColor.Hex("#FFA548"), PxColor.Hex("#FF6A2F"), PxColor.Hex("#DA4E1E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
