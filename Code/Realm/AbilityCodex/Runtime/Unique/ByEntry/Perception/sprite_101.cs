
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SubtleHearingSystem : AbilitySystem
    {
        internal SubtleHearingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：听到心跳，记下这个人的节拍。
            bool found = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !found) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f);

            if (!found) return;

            // 第二段：心跳被听见的那一瞬，声波顺着节拍炸开，把人震得站不住。
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.9f, 1.3f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f + pCtx.Stage * 0.25f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }
}
