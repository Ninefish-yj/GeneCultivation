
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LogicLockSystem : AbilitySystem
    {
        internal LogicLockSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 逻辑锁：先锁死思维，再用持续悖论场维持死循环
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            bool loop = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", loop ? 3f : 2f);
            AbilityKit.SpawnField(pCtx, radius, 2.4f + pCtx.Stage * 0.3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
