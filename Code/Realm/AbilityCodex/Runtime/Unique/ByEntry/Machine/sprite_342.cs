// ============================================================
// 文件: sprite_342.cs
// 职责: 342 铁流：固态金属像水一样流淌，把战场变成泥沼。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>342 铁流：固态金属像水一样流淌，把战场变成泥沼。</summary>
    internal sealed class S342System : AbilitySystem
    {
        internal S342System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 险被铁流吞没
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
        }
    }
}
