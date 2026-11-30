
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S293System : AbilitySystem
    {
        internal S293System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            bool nearDeath = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.3f;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (nearDeath ? 0.55f : 0.18f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (nearDeath) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage);
        }
    }
}
