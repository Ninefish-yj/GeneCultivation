// ============================================================
// 文件: sprite_284.cs
// 职责: 284 枯荣：半边枯萎半边疯长，生死在同一个人身上拉扯。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>284 枯荣：半边枯萎半边疯长，生死在同一个人身上拉扯。</summary>
    internal sealed class S284System : AbilitySystem
    {
        internal S284System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 增生的一半反哺
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }
}
