using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火萤·围旋（tq_huoying_rao）：sprite_082「火萤」的特征技。
    /// 母题 Projectile#3；群萤围着人打转，袖口领口都被钻遍，拍得死一只，拍不死一层。
    /// </summary>
    public sealed class PxTechHuoyingRao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoying_rao", "火萤·围旋", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 3, 3831,
            180f, 124f, 90f, 102f, 2.8f,
            0.4f, 52f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FCECCC"), PxColor.Hex("#F8D698"), PxColor.Hex("#EFB24A"), PxColor.Hex("#C58335"), PxColor.Hex("#8C5422"), PxColor.Hex("#4F2F14"), PxColor.Hex("#341D0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCECCC"), PxColor.Hex("#F7C955"), PxColor.Hex("#EFB24A"), PxColor.Hex("#D2722C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
