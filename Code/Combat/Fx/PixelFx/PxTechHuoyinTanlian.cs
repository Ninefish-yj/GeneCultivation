using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火引·弹捻（tq_huoyin_tanlian）：sprite_067「火引」的普攻起手。
    /// 母题 Projectile#1；纸捻火引往空中一弹，一道直火线送出去，像一封送出去的信，落谁身上谁拆。
    /// </summary>
    public sealed class PxTechHuoyinTanlian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyin_tanlian", "火引·弹捻", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 1780,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 46f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FCE9CC"), PxColor.Hex("#FAD098"), PxColor.Hex("#F2A44A"), PxColor.Hex("#C77A35"), PxColor.Hex("#8D4F22"), PxColor.Hex("#502C14"), PxColor.Hex("#341C0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE9CC"), PxColor.Hex("#F8C255"), PxColor.Hex("#F2A44A"), PxColor.Hex("#D36B2C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
