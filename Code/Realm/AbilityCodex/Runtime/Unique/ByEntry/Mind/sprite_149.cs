// ============================================================
// 文件: sprite_149.cs
// 职责: 149 逆反：让伤人之意折回自身，恶念越重回旋越狠；施法者须时时自省，出手反而变慢。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>149 逆反：让伤人之意折回自身，恶念越重回旋越狠；施法者须时时自省，出手反而变慢。</summary>
    internal sealed class S149System : AbilitySystem
    {
        internal S149System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float backlash = pCtx.Target != null ? 1f - pCtx.Target.getHealthRatio() : 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + backlash * 0.18f)); // 恶念回旋，伤及自身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f); // 意图被硬生生打断
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 出手前先自省，锐气尽失
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 慎之又慎，动作迟滞
        }
    }
}
