
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BarrierSystem : AbilitySystem
    {
        internal BarrierSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 越是残血，屏障撑得越紧（非阶段分支）
            bool desperate = pCtx.Caster.getHealthRatio() < 0.5f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", (desperate ? 5.5f : 3.8f) + pCtx.Stage * 0.6f);
            AbilityKit.SpawnField(pCtx, radius, (desperate ? 5f : 3.6f) + pCtx.Stage * 0.5f, 1f);

            if (desperate)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);

            // 撞上力场的人会被无形的墙面顶住
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 1f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 维持屏障持续耗神：盾还在，人就一直虚弱
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            bool desperate = pCtx.Caster != null && pCtx.Caster.getHealthRatio() < 0.5f;
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage,
                desperate ? 0.85f : 0.72f, desperate ? 0.14f : 0.08f);
        }
    }
}
