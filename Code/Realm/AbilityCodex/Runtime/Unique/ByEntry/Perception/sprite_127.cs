
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbsoluteInsightSystem : AbilitySystem
    {
        internal AbsoluteInsightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage * 0.6f);

            // 第一段：看穿伪装，把"本体"从人群里挑出来记住。
            bool pierced = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !pierced) AbilityKit.Mark(pCtx, pCtx.Target);
            if (!pierced) return;

            // 第二段：本质被点破之后，护甲与伪装都不再算数。
            float truth = hasTarget && pCtx.Target.getHealthRatio() > 0.7f ? 1.25f : 1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.05f) * truth);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            // 看见本质太痛苦，但也让他暂时不再被幻象牵着走。
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
