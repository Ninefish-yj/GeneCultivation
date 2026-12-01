
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FleshRebirthSystem : AbilitySystem
    {
        internal FleshRebirthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 以血肉为代价重塑身体：伤得越狠，翻涌得越凶
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.10f + missing * 0.42f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, 2.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage * 0.8f);
            if (missing > 0.7f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 濒死那一刻血肉自行翻涌，把人从鬼门关拽回来
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 14f, 0.25f);
        }
    }
}
