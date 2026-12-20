using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·环声（tq_fengming_huansheng）：sprite_115「凤鸣」的特征技。
    /// 母题 Roar#1；一声凤鸣环形荡开，声不震耳，周围人的勇气像被火舔过一样瘪下去，抬手都慢了一线。
    /// </summary>
    public sealed class PxTechFengmingHuansheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_huansheng", "凤鸣·环声", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 1, 8129,
            228f, 150f, 114f, 124f, 2.8f,
            0.36f, 58f, 0.75f, 0f, 8,
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFB985"), PxColor.Hex("#FF6C1E"), PxColor.Hex("#D05518"), PxColor.Hex("#923811"), PxColor.Hex("#53200A"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFA63F"), PxColor.Hex("#FF6C1E"), PxColor.Hex("#DA4F16") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
