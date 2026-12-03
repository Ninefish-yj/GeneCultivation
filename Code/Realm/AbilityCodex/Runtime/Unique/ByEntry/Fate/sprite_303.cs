
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ContractSystem : AbilitySystem
    {
        internal ContractSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 契约只有在"双方都还在约内"时才算真立下：看目标是否站在契圈里。
            bool bound = pCtx.Target != null && pCtx.Target.isAlive()
                && Vector2.Distance(pCtx.Target.current_position, pCtx.Center) <= radius;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.12f);
            if (bound)
            {
                // 违约者被记账，后续还会追讨。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
