using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SharedPainSystem : AbilitySystem
    {
        internal SharedPainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            // 已经带着伤的人，痛觉被放大的倍率完全不同
            bool agonized = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.6f;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (agonized ? 0.30f : 0.16f);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (3f + pCtx.Stage) * (agonized ? 1.4f : 1f));
            // 分到自己身上的那一份，跑不掉
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.8f);

            if (agonized)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.3f + pCtx.Stage * 0.3f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f);
        }
    }
}
