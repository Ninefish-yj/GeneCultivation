
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S181System : AbilitySystem
    {
        internal S181System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f, true);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
        }
    }
}
