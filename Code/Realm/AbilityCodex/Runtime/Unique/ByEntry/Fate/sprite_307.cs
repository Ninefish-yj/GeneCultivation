// ============================================================
// 文件: sprite_307.cs
// 职责: 307 因果倒置：先见其果，再补其因，伤害与控制在顺序上颠倒。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>307 因果倒置：先见其果，再补其因，伤害与控制在顺序上颠倒。</summary>
    internal sealed class S307System : AbilitySystem
    {
        internal S307System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f); // 果先到
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f); // 因后至
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 困在倒置因果里
        }
    }
}
