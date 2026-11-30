
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FortuneWheelSystem : AbilitySystem
    {
        internal FortuneWheelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 命运三面：出手 / 护身 / 拨开。每一面都留下一个具体结果，而不只是挂状态。
            int roll = Random.Range(0, 3);
            if (roll == 0)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.10f);
            }
            else if (roll == 1)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.5f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
