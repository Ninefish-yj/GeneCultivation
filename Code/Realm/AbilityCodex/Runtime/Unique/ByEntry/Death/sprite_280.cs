
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeadSilenceSystem : AbilitySystem
    {
        internal DeadSilenceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 2f, 9f);
            // 死寂把一片区域抽成真空，连声音都消失
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            // 生机越盛，被死寂压住时越像被钉在原地
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.7f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f);
        }
    }
}
