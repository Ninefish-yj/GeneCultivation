
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CursedLuckSystem : AbilitySystem
    {
        internal CursedLuckSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 目标越虚弱，厄运缠得越深。
            float deep = pCtx.Target != null && pCtx.Target.isAlive() ? 1f - pCtx.Target.getHealthRatio() : 0.4f;
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.8f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + deep * 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            // 厄运在场内持续结算，不只是起手挂一层状态。
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
