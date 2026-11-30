
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S005System : AbilitySystem
    {
        internal S005System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f), "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
            }
        }
    }
}
