
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S042System : AbilitySystem
    {
        internal S042System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f), 2f + pCtx.Stage, 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
        }
    }
}
