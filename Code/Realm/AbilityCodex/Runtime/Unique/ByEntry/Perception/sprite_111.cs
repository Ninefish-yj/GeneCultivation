
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S111System : AbilitySystem
    {
        internal S111System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.SpawnField(pCtx, radius, 2.5f, 1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
    }
}
