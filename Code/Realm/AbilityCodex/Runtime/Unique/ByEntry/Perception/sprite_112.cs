
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WeakPointSystem : AbilitySystem
    {
        internal WeakPointSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：把破绽"看住"，那个缝隙在眼里会一直亮着。
            bool marked = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !marked) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.4f);

            if (!marked) return;

            // 第二段：缝隙被反复看过之后，一刀就够。
            float gap = hasTarget && pCtx.Target.getHealthRatio() < 0.5f ? 1.5f : 1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f * gap);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
        }
    }
}
