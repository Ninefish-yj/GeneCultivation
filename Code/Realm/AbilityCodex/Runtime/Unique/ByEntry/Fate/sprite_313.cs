
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DestinyGuardSystem : AbilitySystem
    {
        internal DestinyGuardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float max = pCtx.Caster.getMaxHealth();
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            // 命越悬，护体越厚——这是"命中注定不该死"的具体兑现。
            AbilityKit.SelfHeal(pCtx.Caster, max * (0.04f + missing * 0.08f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (missing > 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 25f, 0.12f);
        }
    }
}
