
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class KnellSystem : AbilitySystem
    {
        internal KnellSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.15f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            // 低沉的钟声把敌人震离原地
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
            // 命数将尽者听到的是自己的丧钟，当场怔住
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
