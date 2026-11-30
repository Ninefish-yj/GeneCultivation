
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S268System : AbilitySystem
    {
        internal S268System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx.Stage >= 2 && pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
            {
                float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 8f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.35f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }
}
