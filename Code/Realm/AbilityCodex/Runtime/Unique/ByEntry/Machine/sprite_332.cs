
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IronBodySystem : AbilitySystem
    {
        internal IronBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage);
            if (pCtx.Caster.getHealthRatio() < 0.4f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 金属化躯体把钝击硬顶回去：重击减伤少、反弹多
            float reduce = pIncomingDamage > pCtx.Caster.getMaxHealth() * 0.2f ? 0.60f : 0.78f;
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, reduce, 0.35f);
        }
    }
}
