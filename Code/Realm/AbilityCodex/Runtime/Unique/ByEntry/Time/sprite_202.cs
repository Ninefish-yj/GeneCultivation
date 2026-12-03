
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LagSystem : AbilitySystem
    {
        internal LagSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.55f, "slow", 2.2f);
            // 非阶段差异：先给目标种下"错位"印记，下一次施法兑现为定身
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f + pCtx.Stage * 0.3f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
