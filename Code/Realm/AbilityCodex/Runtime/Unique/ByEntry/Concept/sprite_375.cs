
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TippingPointSystem : AbilitySystem
    {
        internal TippingPointSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float ratio = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 1f;
            bool primed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            if (!primed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (ratio < 0.45f ? 0.52f : 0.3f));
            if (ratio < 0.45f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            }
        }
    }
}
