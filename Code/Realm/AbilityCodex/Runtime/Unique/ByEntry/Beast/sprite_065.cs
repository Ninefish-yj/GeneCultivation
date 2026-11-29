// ============================================================
// 文件: sprite_065.cs
// 职责: 065 百兽衣衣：披起百兽之影，血性、护体与威压同时上身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>065 百兽衣衣：披起百兽之影，血性、护体与威压同时上身。</summary>
    internal sealed class S065System : AbilitySystem
    {
        internal S065System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 血性上身
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 兽甲护体
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 百兽威压
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 兽性催生自愈
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 人形渐失，彻底兽化
        }
    }
}
