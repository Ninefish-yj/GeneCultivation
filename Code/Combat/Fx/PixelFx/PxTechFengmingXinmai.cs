using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·心脉（tq_fengming_xinmai）：sprite_115「凤鸣」的护体技。
    /// 母题 BuffAura#2；凤鸣落处心脉随节拍轻拍，热意顺着血脉涌上来，胆气随之振起，声散之后羽翼仍在身后。
    /// </summary>
    public sealed class PxTechFengmingXinmai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_xinmai", "凤鸣·心脉", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 2, 8268,
            228f, 150f, 114f, 124f, 2.8f,
            0.34f, 50f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDCC1"), PxColor.Hex("#FFB682"), PxColor.Hex("#FF6616"), PxColor.Hex("#D05113"), PxColor.Hex("#92360E"), PxColor.Hex("#531E09"), PxColor.Hex("#351407"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC1"), PxColor.Hex("#FFA33B"), PxColor.Hex("#FF6616"), PxColor.Hex("#DA4C12") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
