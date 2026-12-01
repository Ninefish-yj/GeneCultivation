using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BeastMantleSystem : AbilitySystem
    {
        internal BeastMantleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float hp = pCtx.Caster.getHealthRatio();
            // 血腥味一起，披着的兽皮就压不住了
            bool bloodScent = hp < 0.5f;

            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);

            if (bloodScent)
            {
                // 半人半兽：兽影扑出去替他咬开一条路
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, damage * 0.1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "slowness", 2f);
            }

            // 兽性残留：用多了越来越难压住杀意
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
    }
}
