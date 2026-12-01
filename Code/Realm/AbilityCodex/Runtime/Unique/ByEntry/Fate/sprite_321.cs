
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SharedDestinySystem : AbilitySystem
    {
        internal SharedDestinySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float shared = pCtx.Target != null && pCtx.Target.isAlive() ? 1f - pCtx.Target.getHealthRatio() : 0.3f;
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (0.14f + shared * 0.12f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            // 一损俱损：敌人越虚弱，他也能共到一点生机。
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f * (1f + shared));
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
        }
    }
}
