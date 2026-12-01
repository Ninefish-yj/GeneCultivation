
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NegationSystem : AbilitySystem
    {
        internal NegationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            bool vanished = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage * 0.4f);

            if (vanished)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            }
            else if (Random.value < 0.5f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
        }
    }
}
