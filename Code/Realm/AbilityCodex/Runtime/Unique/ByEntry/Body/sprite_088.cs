using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>铜筋铁骨：筋骨一齐强化，硬接重锤只退半步，反手把人顶开；代价是沉得像块铁。</summary>
    internal sealed class BronzeSinewSystem : AbilitySystem
    {
        internal BronzeSinewSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);

            // 力气还足就趁机顶开一片，力气不济就先稳住自己（血量分支，非 Stage）
            if (pCtx.Caster.getHealthRatio() > 0.7f)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f + pCtx.Stage * 0.3f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.4f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.75f, 0.15f);
        }
    }
}
