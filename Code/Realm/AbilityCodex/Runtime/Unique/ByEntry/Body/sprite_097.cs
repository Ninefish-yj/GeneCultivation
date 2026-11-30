
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S097System : AbilitySystem
    {
        internal S097System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 1.5f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, outer, "weakened", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
