
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ConsequenceFirstSystem : AbilitySystem
    {
        internal ConsequenceFirstSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6.5f);
            bool rewound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!rewound)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.4f);
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                return;
            }

            float ratio = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 1f;
            float weight = ratio < 0.4f ? 0.52f : 0.32f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weight + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
