// ============================================================
// 文件: sprite_262.cs
// 职责: 262 万物复苏：先落复苏浪潮再留续愈领域；三段耗尽生机，瞬息衰老。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>262 万物复苏：先落复苏浪潮再留续愈领域；三段耗尽生机，瞬息衰老。</summary>
    internal sealed class S262System : AbilitySystem
    {
        internal S262System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.4f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + missing * 0.12f));
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 二段：自己也被浪潮拉起
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 复苏他人，自身瞬息衰老
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }
}
