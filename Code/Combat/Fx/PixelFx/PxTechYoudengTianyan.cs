using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 油灯·添焰（tq_youdeng_tianyan）：sprite_072「油灯」的特征技。
    /// 母题 BuffAura#1；往灯里添一勺寿油，灯焰立时拔高一圈，灯下的人暖亮安稳，影子都缩了回去。
    /// </summary>
    public sealed class PxTechYoudengTianyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youdeng_tianyan", "油灯·添焰", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 2508,
            180f, 124f, 90f, 102f, 2.8f,
            0.38f, 52f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FCECCE"), PxColor.Hex("#FAD79E"), PxColor.Hex("#F2B458"), PxColor.Hex("#C7843E"), PxColor.Hex("#8D5528"), PxColor.Hex("#502F17"), PxColor.Hex("#341E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCECCE"), PxColor.Hex("#F8CA5C"), PxColor.Hex("#F2B458"), PxColor.Hex("#D37333") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
