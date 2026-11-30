using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CatNineLivesSystem : AbilitySystem
    {
        internal CatNineLivesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float hp = pCtx.Caster.getHealthRatio();
            float maxHp = pCtx.Caster.getMaxHealth();
            // 命快没了才会认真护住最后一条
            bool dying = hp < 0.4f;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage + (dying ? 2f : 0f));
            AbilityKit.SelfHeal(pCtx.Caster, maxHp * (dying ? 0.22f : 0.12f) + maxHp * pCtx.Stage * 0.02f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.3f);

            if (dying)
            {
                // 残命之身：先吓退周围一圈，给自己留出喘息的空当
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.0f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 致命一击时"消耗"一条命：免死并回一口气，命数用尽即真死
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 20f, 0.15f);
        }
    }
}
