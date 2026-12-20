using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火绒·贴肉（tq_huorong_tierou）：sprite_057「火绒」的普攻起手。
    /// 母题 BuffAura#2；最冷的时候把怀里火绒贴肉一按，心脉双拍，这一下子血就热了，热完也退得干净。
    /// </summary>
    public sealed class PxTechHuorongTierou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huorong_tierou", "火绒·贴肉", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 2, 8548,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#F7E5CD"), PxColor.Hex("#EFC79A"), PxColor.Hex("#D88F50"), PxColor.Hex("#B66C39"), PxColor.Hex("#834625"), PxColor.Hex("#4A2716"), PxColor.Hex("#31190E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E5CD"), PxColor.Hex("#ECB858"), PxColor.Hex("#D88F50"), PxColor.Hex("#C6602F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
