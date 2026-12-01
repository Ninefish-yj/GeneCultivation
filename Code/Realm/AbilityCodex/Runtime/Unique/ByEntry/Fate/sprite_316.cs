
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EquivalentExchangeSystem : AbilitySystem
    {
        internal EquivalentExchangeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            // 越虚弱，付出的代价越重，换回的也越多——等价交换的账必须平。
            float pay = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pay * 0.22f));
            if (pay > 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }
}
