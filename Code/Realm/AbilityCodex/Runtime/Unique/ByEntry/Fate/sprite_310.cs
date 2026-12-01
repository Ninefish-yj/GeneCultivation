
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RetributionSystem : AbilitySystem
    {
        internal RetributionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 对越"壮"的目标，报应越重。
            bool hardened = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() > 0.5f;
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (hardened ? 0.20f : 0.12f));
            if (hardened)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.90f, 0.45f);
        }
    }
}
