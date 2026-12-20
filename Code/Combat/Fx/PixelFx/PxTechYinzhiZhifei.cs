using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引纸·纸飞（tq_yinzhi_zhifei）：sprite_068「引纸」的普攻起手。
    /// 母题 Wave#1；纸片一飞，三重火浪跟着纸去找下家，纸燃成灰，火就扑到灰落的地方。
    /// </summary>
    public sealed class PxTechYinzhiZhifei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinzhi_zhifei", "引纸·纸飞", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 1925,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 48f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FCE7C9"), PxColor.Hex("#F9CC92"), PxColor.Hex("#F09A3C"), PxColor.Hex("#C6732C"), PxColor.Hex("#8C4B1D"), PxColor.Hex("#4F2A11"), PxColor.Hex("#341A0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE7C9"), PxColor.Hex("#F8BD4E"), PxColor.Hex("#F09A3C"), PxColor.Hex("#D26625") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
