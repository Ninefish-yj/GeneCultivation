
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S022System : AbilitySystem
    {
        internal S022System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 8f), "slowness", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
