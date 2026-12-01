
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RequiemSystem : AbilitySystem
    {
        internal RequiemSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            // 将死之人在安魂声里彻底睡去，生机旺盛者只是恍惚
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.35f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            }
            else
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
