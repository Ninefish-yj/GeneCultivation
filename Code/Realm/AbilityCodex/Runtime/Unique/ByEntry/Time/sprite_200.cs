
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HasteSystem : AbilitySystem
    {
        internal HasteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.3f);
            // 加速冲锋把周围敌人撞开，产生真实位移
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.5f + pCtx.Stage * 0.4f);
            // 非阶段差异：气血过半以上是纯粹的爆发，低于一半则借命硬撑并回补
            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.5f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
