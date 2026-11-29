// ============================================================
// 文件: sprite_327.cs
// 职责: 327 福祸相依：福祸在目标身上快速翻转，连施法者也难辨。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>327 福祸相依：福祸在目标身上快速翻转，连施法者也难辨。</summary>
    internal sealed class S327System : AbilitySystem
    {
        internal S327System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (Random.value < 0.5f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f);
        }
    }
}
