
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ScentTraceSystem : AbilitySystem
    {
        internal ScentTraceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：把空气里的味道读出来，并让它凝成一条看得见的痕迹。
            bool traced = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !traced) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.75f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 2.5f + pCtx.Stage * 0.4f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.2f);

            if (!traced) return;

            // 第二段：顺着味道追到人身上，那口气息反过来侵蚀他。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slow", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
