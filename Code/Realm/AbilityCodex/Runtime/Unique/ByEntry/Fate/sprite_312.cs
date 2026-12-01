
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ExchangeSystem : AbilitySystem
    {
        internal ExchangeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 与命运做一次真正的"交换"：位置互换。
            bool traded = AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
            if (traded)
            {
                // 换来了敌人的一次失手。
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.18f);
            }
            else
            {
                // 换不到，只能用自己的气血先垫上。
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
