// ============================================================
// 文件: sprite_044.cs
// 职责: 044 蜂群：蜂群盘踞施毒，三段蜂毒也进了自己血里。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>044 蜂群：蜂群盘踞施毒，三段蜂毒也进了自己血里。</summary>
    internal sealed class SwarmSystem : AbilitySystem
    {
        internal SwarmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "poisoned", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
