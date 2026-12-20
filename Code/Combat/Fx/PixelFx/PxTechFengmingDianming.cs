using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·点鸣（tq_fengming_dianming）：sprite_115「凤鸣」的普攻起手。
    /// 母题 Roar#3；喉中自鸣一声清越短啸，像指尖弹了一下弦，音波荡开，挨近的人心头先怯了半分。
    /// </summary>
    public sealed class PxTechFengmingDianming : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_dianming", "凤鸣·点鸣", 228, 150, 114, 124, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 3, 8126,
            228f, 150f, 114f, 124f, 1.7f,
            0.36f, 50f, 0.6f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDBC0"), PxColor.Hex("#FFB37F"), PxColor.Hex("#FF5E0E"), PxColor.Hex("#D04C0D"), PxColor.Hex("#92330A"), PxColor.Hex("#531C07"), PxColor.Hex("#351306"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBC0"), PxColor.Hex("#FF9F37"), PxColor.Hex("#FF5E0E"), PxColor.Hex("#DA480E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
