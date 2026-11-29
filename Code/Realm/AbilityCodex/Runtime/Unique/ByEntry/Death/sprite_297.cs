// ============================================================
// 文件: sprite_297.cs
// 职责: 297 万物终结：把一整片区域推向终结，代价是施法者也归于沉寂。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>297 万物终结：把一整片区域推向终结，代价是施法者也归于沉寂。</summary>
    internal sealed class S297System : AbilitySystem
    {
        internal S297System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.6f, 2.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 触及终结，渐归沉寂
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
        }
    }
}
