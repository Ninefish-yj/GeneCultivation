// ============================================================
// 文件: sprite_312.cs
// 职责: 312 交换：失去一部分自己，换回对周围的一次清算。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>312 交换：失去一部分自己，换回对周围的一次清算。</summary>
    internal sealed class S312System : AbilitySystem
    {
        internal S312System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage); // 失去的 A
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 换回的 B
        }
    }
}
