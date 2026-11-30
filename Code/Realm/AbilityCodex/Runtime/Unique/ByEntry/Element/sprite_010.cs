
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S010System : AbilitySystem
    {
        internal S010System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
        }
    }
}
