
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S007System : AbilitySystem
    {
        internal S007System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float tight = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "stunned", 1.4f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight * 1.4f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
