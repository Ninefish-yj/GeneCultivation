
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SlowFieldSystem : AbilitySystem
    {
        internal SlowFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 先埋一段"迟滞"时序：短时场铺开，OnTick 里逐步兑现减速
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            // 非阶段差异：目标体弱则时间胶着更深，直接钉住
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.4f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f + pCtx.Stage * 0.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
