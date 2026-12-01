
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ImmortalitySystem : AbilitySystem
    {
        internal ImmortalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 把生命状态锚定住：伤口会闭合，岁月留不下痕迹
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.12f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.6f);
            if (missing > 0.5f)
                // 濒死时才露出的那点底气
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            if (pCtx.Stage >= 3)
                // 永生剥夺了成长，也让他懒得再躲
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 刀兵与岁月都难在他身上留下痕迹，但不是完全无效
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.55f, 0f);
        }
    }
}
