// ============================================================
// 文件: sprite_268.cs
// 职责: 268 亡者之眼：先看见死期，再在死期到来时补上一击。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>268 亡者之眼：先看见死期，再在死期到来时补上一击。</summary>
    internal sealed class S268System : AbilitySystem
    {
        internal S268System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx.Stage >= 2 && pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
            {
                // 二段：死期已至的目标被直接看穿
                float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 8f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.35f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下死兆
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 看见自己的死期，只能偷生
        }
    }
}
