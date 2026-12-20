using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引纸·连片（tq_yinzhi_lianpian）：sprite_068「引纸」的特征技。
    /// 母题 Chain#0；纸屑落地带着蓝火，折线连锁一片连着另一片，纸尽火休，仍是行走江湖的小手段。
    /// </summary>
    public sealed class PxTechYinzhiLianpian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinzhi_lianpian", "引纸·连片", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 2017,
            180f, 124f, 90f, 102f, 2.8f,
            0.4f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFEACC"), PxColor.Hex("#FFD399"), PxColor.Hex("#FFAA4C"), PxColor.Hex("#D07E36"), PxColor.Hex("#925123"), PxColor.Hex("#532D15"), PxColor.Hex("#351C0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEACC"), PxColor.Hex("#FFC556"), PxColor.Hex("#FFAA4C"), PxColor.Hex("#DA6E2D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
