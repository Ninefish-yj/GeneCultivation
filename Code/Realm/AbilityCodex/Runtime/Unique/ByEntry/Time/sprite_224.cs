
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilentYearsSystem : AbilitySystem
    {
        internal SilentYearsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Terrain 语义：岁月侵蚀改写脚下地形，万物蒙尘
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.8f + pCtx.Stage * 0.08f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.5f);
            // 非阶段差异：活物越虚弱，被岁月压得越沉
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f + pCtx.Stage * 0.1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
