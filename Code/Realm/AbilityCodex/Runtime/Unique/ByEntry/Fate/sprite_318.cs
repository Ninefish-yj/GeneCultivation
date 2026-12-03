
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class KarmicChainSystem : AbilitySystem
    {
        internal KarmicChainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool chained = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f);
            if (chained)
            {
                // 旧账已被锁死，此刻一并结算。
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.16f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
