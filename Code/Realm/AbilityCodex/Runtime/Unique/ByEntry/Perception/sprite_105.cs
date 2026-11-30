
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S105System : AbilitySystem
    {
        internal S105System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
