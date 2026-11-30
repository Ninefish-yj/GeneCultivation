
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HealingTouchSystem : AbilitySystem
    {
        internal HealingTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.30f + missing * 0.70f);
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster)
            {
                // 亲手按住伤口：治疗集中在目标身上，自己贴进去一点养分
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Target.current_position, 1.8f, amount);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.015f + missing * 0.02f));
            }
            else
            {
                // 无人可救时把养分收回自身，铺一层薄壳护住创口
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), amount * 0.8f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(2f, pCtx.Entry.Duration));
            }
            if (missing > 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f);
        }
    }
}
