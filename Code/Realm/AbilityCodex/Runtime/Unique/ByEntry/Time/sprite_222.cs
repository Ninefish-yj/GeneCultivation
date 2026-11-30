
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S222System : AbilitySystem
    {
        internal S222System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3.5f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }
}
