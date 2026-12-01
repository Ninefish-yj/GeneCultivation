
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ConceptDevourSystem : AbilitySystem
    {
        internal ConceptDevourSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool weak = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.6f;
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weak ? 0.22f : 0.12f));

            if (weak)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }
            AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 2f);
        }
    }
}
