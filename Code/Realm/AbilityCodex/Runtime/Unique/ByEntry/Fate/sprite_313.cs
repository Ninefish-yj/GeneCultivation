// ============================================================
// 文件: sprite_313.cs
// 职责: 313 天命护体：以天命抵消一次必死之灾，每用一次天命薄一分。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>313 天命护体：以天命抵消一次必死之灾，每用一次天命薄一分。</summary>
    internal sealed class S313System : AbilitySystem
    {
        internal S313System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 天命被消耗
        }
    }
}
