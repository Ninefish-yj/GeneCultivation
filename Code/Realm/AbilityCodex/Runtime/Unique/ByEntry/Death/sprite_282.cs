// ============================================================
// 文件: sprite_282.cs
// 职责: 282 怨灵：死者怨念成形，扑向生前所恨之人。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>282 怨灵：死者怨念成形，扑向生前所恨之人。</summary>
    internal sealed class S282System : AbilitySystem
    {
        internal S282System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 怨念催动自身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 怨念反噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }
}
