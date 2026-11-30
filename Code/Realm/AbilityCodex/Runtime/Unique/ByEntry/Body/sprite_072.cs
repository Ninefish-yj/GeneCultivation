
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S072System : AbilitySystem
    {
        internal S072System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f + (pCtx.Stage >= 2 ? 0.6f : 0f), 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.85f, 0.20f);
        }
    }
}
