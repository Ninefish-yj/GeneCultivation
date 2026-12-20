using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔河·淌开（tq_ronghe_tangkai）：sprite_018「熔河」的普攻起手。
    /// 母题 Wave#2；一道赤河在地面慢慢淌开，沿途的地与甲一并化开，河不追人，挡在前面的自己先陷进去。
    /// </summary>
    public sealed class PxTechRongheTangkai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ronghe_tangkai", "熔河·淌开", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 2, 3378,
            204f, 136f, 102f, 112f, 2f,
            0.38f, 48f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD4BE"), PxColor.Hex("#FFA57C"), PxColor.Hex("#FF3E08"), PxColor.Hex("#D03709"), PxColor.Hex("#922608"), PxColor.Hex("#531506"), PxColor.Hex("#350F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4BE"), PxColor.Hex("#FF8F34"), PxColor.Hex("#FF3E08"), PxColor.Hex("#DA380B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
