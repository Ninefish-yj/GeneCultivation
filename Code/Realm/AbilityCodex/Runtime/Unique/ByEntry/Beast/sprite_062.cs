using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BullRageSystem : AbilitySystem
    {
        internal BullRageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 越伤越凶：怒意与出手分量都按伤口算
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + missing * 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.08f + missing * 0.14f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f + missing * 1.2f);

            if (missing > 0.5f)
            {
                // 半身是伤：疼觉被怒火盖住，硬顶着往里撞
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.2f);
            }

            // 怒火熄灭后，被忽略的伤一起算账
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
