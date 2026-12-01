
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class InevitabilitySystem : AbilitySystem
    {
        internal InevitabilitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);

            float ratio = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 1f;
            if (ratio < 0.35f && AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            }
        }
    }
}
