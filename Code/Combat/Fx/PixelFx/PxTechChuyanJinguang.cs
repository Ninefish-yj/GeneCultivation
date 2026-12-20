using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·金冠（tq_chuyan_jinguang）：sprite_127「初炎」的终结技。
    /// 母题 Corona#1；掌心金焰绽成一圈小冠，纯净得像一颗种子压轴亮起，往后九重之路还一步未走。
    /// </summary>
    public sealed class PxTechChuyanJinguang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_jinguang", "初炎·金冠", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 1, 1828,
            252f, 166f, 126f, 138f, 2.8f,
            0.48f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF6DD"), PxColor.Hex("#FFEBBC"), PxColor.Hex("#FFE4A0"), PxColor.Hex("#D0A46E"), PxColor.Hex("#926845"), PxColor.Hex("#533A27"), PxColor.Hex("#352318"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6DD"), PxColor.Hex("#FFE280"), PxColor.Hex("#FFE4A0"), PxColor.Hex("#DA8B57") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
