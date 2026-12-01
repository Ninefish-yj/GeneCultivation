
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AfterglowSystem : AbilitySystem
    {
        internal AfterglowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // Shield 语义：护盾 + 回血，并在受击时留下反伤/免死窗口
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Clamp(3.5f + missing * 4f + pCtx.Stage * 0.6f, 3.5f, 9f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f);
            // 非阶段差异：伤得越重，定格越久
            if (missing > 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 先削减并反弹一部分，再对致命伤做一次"定格"豁免
            float mul = AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.75f, 0.25f);
            float negate = AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 18f, 0.20f);
            return Mathf.Min(mul, negate);
        }
    }
}
