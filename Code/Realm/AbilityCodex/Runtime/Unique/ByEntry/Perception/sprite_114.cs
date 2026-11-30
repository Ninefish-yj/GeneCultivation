
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S114System : AbilitySystem
    {
        internal S114System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
    }
}
