
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CausalitySystem : AbilitySystem
    {
        internal CausalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool rewired = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!rewired)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                return;
            }

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage * 0.5f);
            float rate = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f ? 0.34f : 0.22f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (rate + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }
}
