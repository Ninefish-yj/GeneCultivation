
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class KarmicJudgmentSystem : AbilitySystem
    {
        internal KarmicJudgmentSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float guilt = pCtx.Target != null && pCtx.Target.isAlive() ? 1f - pCtx.Target.getHealthRatio() : 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (0.10f + guilt * 0.28f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + guilt);
            if (guilt > 0.6f)
            {
                // 罪证确凿：标为待审，后续还会被清算。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
