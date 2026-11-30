
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S377System : AbilitySystem
    {
        internal S377System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
