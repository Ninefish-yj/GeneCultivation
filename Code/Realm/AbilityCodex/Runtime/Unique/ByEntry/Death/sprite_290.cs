
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FerryToYellowSpringsSystem : AbilitySystem
    {
        internal FerryToYellowSpringsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 黄泉引：把目标的魂魄往黄泉方向扯，硬控 + 位移
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            // 魂魄本就衰弱者会被直接扯出，生机旺者只是被拖得踉跄
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.22f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }
    }
}
