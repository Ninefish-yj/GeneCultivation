
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SiphonSystem : AbilitySystem
    {
        internal SiphonSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 在两点之间架起一条无形的压力差：从敌人那侧抽，补到自己这侧。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.12f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, damage * 0.18f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f * pCtx.Stage);

            // 通路一旦记住，第二次握下去就是整簇抽干
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, damage * 0.22f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }

            // 能量只进不出，在体内堆积成眩晕与鼻血
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
