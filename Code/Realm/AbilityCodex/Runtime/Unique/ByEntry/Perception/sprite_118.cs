// ============================================================
// 文件: sprite_118.cs
// 职责: 118 威压：气机外放震慑削韧，三段气势反伤自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>118 威压：气机外放震慑削韧，三段气势反伤自身。</summary>
    internal sealed class IntimidateSystem : AbilitySystem
    {
        internal IntimidateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
