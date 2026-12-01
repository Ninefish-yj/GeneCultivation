
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TrackerSystem : AbilitySystem
    {
        internal TrackerSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);

            // 第一段：把目标的气息拴住，方位与距离一直挂在心上。
            bool closed = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !closed) AbilityKit.Mark(pCtx, pCtx.Target);

            // 追踪不只是"知道"，而是能顺着那条线直接扑过去。
            bool shifted = false;
            if (hasTarget)
            {
                try { shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S109] shift " + ex.Message); }
            }
            if (!shifted)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "weakened", 2.5f);

            if (!closed) return;

            // 第二段：追上之后，被拴住的人无处可躲。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 1f);
        }
    }
}
