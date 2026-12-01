using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ComposureSystem : AbilitySystem
    {
        internal ComposureSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            // 自己心乱时反而更需要按住情绪，护持时间更长、回气更多
            bool shaken = pCtx.Caster.getHealthRatio() < 0.5f;
            float hold = (4f + pCtx.Stage * 1.2f) * (shaken ? 1.3f : 1f);

            AbilityKit.SelfStatus(pCtx.Caster, "shield", hold);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.015f)
                + (shaken ? pCtx.Caster.getMaxHealth() * 0.04f : 0f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);

            // 心如止水，连周围的躁动一起压下去
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        // 心如止水：精神层面的攻击撞上来会被原样弹回去
        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.72f, 0.28f);
        }
    }
}
