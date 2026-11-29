// ============================================================
// 文件: sprite_091.cs
// 职责: 091 裂地击：近处重击、外围震荡，三段裂缝反噬施法者。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>091 裂地击：近处重击、外围震荡，三段裂缝反噬施法者。</summary>
    internal sealed class EarthSplitSystem : AbilitySystem
    {
        internal EarthSplitSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "slowness", 2.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
