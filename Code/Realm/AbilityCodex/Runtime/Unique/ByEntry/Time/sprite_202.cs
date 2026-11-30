
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S202System : AbilitySystem
    {
        internal S202System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.55f, "slow", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
