
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S146System : AbilitySystem
    {
        internal S146System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2.5f);
            }
        }
    }
}
