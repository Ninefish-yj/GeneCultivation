
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S273System : AbilitySystem
    {
        internal S273System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage;
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Max(2f, duration * 0.6f));
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), "slowness", 2f);
            }
        }
    }
}
