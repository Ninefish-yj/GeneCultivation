
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeathSoulDrainSystem : AbilitySystem
    {
        internal DeathSoulDrainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 生命本源衰败者更容易被整条抽出
            bool weak = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (weak ? 0.38f : 0.18f) + damage * pCtx.Stage * 0.03f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (weak ? 0.08f : 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (weak)
                AbilityKit.Mark(pCtx, pCtx.Target);
            else
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f);
        }
    }
}
