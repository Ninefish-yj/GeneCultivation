
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SoulCatchingEyeSystem : AbilitySystem
    {
        internal SoulCatchingEyeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 对视的第一眼，先夺走他的"在"。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.5f);

            // 第一段：把这一双眼睛记住，下一次对视就不只是失神。
            bool gazed = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !gazed) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage * 0.4f);
            if (!gazed) return;

            // 第二段：眼神被彻底锁死，人连魂都僵住一瞬。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.1f + pCtx.Stage * 0.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
        }
    }
}
