
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FortuneAndMisfortuneSystem : AbilitySystem
    {
        internal FortuneAndMisfortuneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (Random.value < 0.5f)
            {
                // 福转为祸：先给他一点甜头的是他自己。
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.12f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            else
            {
                // 祸转为福：他刚占的上风立刻被打断，自己却得了喘息。
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f);
        }
    }
}
