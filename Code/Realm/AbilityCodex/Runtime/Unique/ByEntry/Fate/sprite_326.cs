
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ClosedLoopSystem : AbilitySystem
    {
        internal ClosedLoopSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
            // 闭环：所有单位被拉回重排，等于"回到起点"。
            int looped = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            if (looped > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
        }
    }
}
