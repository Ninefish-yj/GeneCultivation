
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S167System : AbilitySystem
    {
        internal S167System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f), "slowness", 1f);
        }
    }
}
