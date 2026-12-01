
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ThornArmorSystem : AbilitySystem
    {
        internal ThornArmorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 藤蔓在身上织甲：壳先立住，再让刺张开
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            // 刺把贴上来的人弹开半步
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 一拳打上来，反被刺得鲜血淋漓
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.72f, 0.30f);
        }
    }
}
