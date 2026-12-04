
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AllReviveSystem : AbilitySystem
    {
        internal AllReviveSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.4f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 生机重燃：倒下一片，站起来一片
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.4f, 1f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + missing * 0.12f));
            // 复苏者也虚弱，得先给他们撑一层
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            if (missing > 0.6f)
                // 本源的消耗让他几近昏迷，凭一口气硬撑
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2 && (1f - pCtx.Caster.getHealthRatio()) > 0.5f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.006f);
        }
    }
}
