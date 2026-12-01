
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HydraulicSystem : AbilitySystem
    {
        internal HydraulicSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 液压：一掌拍下，残血目标承受的冲击更狠，并把周围拍退
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            bool crush = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (crush ? 0.34f : 0.22f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }
}
