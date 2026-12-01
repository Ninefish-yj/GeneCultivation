
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CostTransferSystem : AbilitySystem
    {
        internal CostTransferSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float max = pCtx.Caster.getMaxHealth();
            // 只有还"有余力"的目标才接得住代价，否则只能自己扛。
            bool canShift = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() > 0.6f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, max * (canShift ? 0.06f : 0.03f));
            if (canShift)
            {
                // 把代价记到健康的目标身上。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.09f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
        }
    }
}
