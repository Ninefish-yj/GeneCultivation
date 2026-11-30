
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S087System : AbilitySystem
    {
        internal S087System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2.5f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage >= 2)
            {
                float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.02f + pCtx.Stage * 0.01f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
            }
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.80f, 0.25f);
        }
    }
}
