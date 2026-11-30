
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S101System : AbilitySystem
    {
        internal S101System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
