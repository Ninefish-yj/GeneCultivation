
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SoulPurgatorySystem : AbilitySystem
    {
        internal SoulPurgatorySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f);
            // 灵魂被拖入炼狱，意志弱者承受更重
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                damage *= 1.6f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            // 炼狱的痛苦也传导到他身上
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
