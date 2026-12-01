using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilentCicadaSystem : AbilitySystem
    {
        internal SilentCicadaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 0.6f);

            // 气足的人被震得更狠，站不稳的只是更晕
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0f;
            if (targetHp > 0.6f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.12f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.4f);

            // 高频也烧他自己的耳膜
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f + pCtx.Stage * 0.5f);
        }
    }
}
