using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 游焰·缠扰（tq_youyan_chanrao）：sprite_026「游焰」的控制技。
    /// 母题 Chain#2；游焰贴身缠扰不休，火舌顺着衣缝游走，被缠的人手脚发滞，想快步换位也脱不开这团火。
    /// </summary>
    public sealed class PxTechYouyanChanrao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youyan_chanrao", "游焰·缠扰", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 4555,
            228f, 150f, 114f, 124f, 2.4f,
            0.42f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEFCF"), PxColor.Hex("#FFDE9E"), PxColor.Hex("#FFC45A"), PxColor.Hex("#D08F3F"), PxColor.Hex("#925C29"), PxColor.Hex("#533318"), PxColor.Hex("#351F0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFCF"), PxColor.Hex("#FFD25D"), PxColor.Hex("#FFC45A"), PxColor.Hex("#DA7B34") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
