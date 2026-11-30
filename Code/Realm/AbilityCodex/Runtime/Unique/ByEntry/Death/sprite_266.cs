
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S266System : AbilitySystem
    {
        internal S266System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(2.5f, pCtx.Entry.Duration);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), 3f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
