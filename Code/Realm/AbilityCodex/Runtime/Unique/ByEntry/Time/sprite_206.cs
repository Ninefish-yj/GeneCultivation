
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class YearMarkSystem : AbilitySystem
    {
        internal YearMarkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool reopened = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (reopened)
            {
                // 印记被唤醒：旧伤复发，衰老叠加迟滞
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.07f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.6f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "poisoned", 2.5f);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
