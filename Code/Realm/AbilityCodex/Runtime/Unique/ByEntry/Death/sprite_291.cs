
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class UniversalDecaySystem : AbilitySystem
    {
        internal UniversalDecaySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 9f);
            // 万物凋敝：一片区域的生命全部加速衰亡，落地持续 tick
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1.1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            // 本就衰败者被腐化侵蚀，强盛者则只是被拖慢
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.4f);
        }
    }
}
