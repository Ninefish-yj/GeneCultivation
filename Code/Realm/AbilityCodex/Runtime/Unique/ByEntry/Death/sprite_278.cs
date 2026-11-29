// ============================================================
// 文件: sprite_278.cs
// 职责: 278 抽魂：从活体直接抽走本源，抽得越狠自身越虚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>278 抽魂：从活体直接抽走本源，抽得越狠自身越虚。</summary>
    internal sealed class S278System : AbilitySystem
    {
        internal S278System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.07f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
