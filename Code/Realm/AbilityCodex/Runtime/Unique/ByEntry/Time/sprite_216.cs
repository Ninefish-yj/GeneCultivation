
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LifespanClockSystem : AbilitySystem
    {
        internal LifespanClockSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Dot 语义：寿命之钟持续走字，OnTick 里逐跳抽走生机
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.6f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.2f);
            // 非阶段差异：目标越虚弱，寿命流逝越快
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3.5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f);
        }
    }
}
