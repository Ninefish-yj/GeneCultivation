
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S229System : AbilitySystem
    {
        internal S229System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.25f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
