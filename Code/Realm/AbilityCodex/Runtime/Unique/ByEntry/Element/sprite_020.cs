
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S020System : AbilitySystem
    {
        internal S020System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2f);
                return;
            }
            float wide = Mathf.Clamp(radius * (1.1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, wide, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "weakened", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
    }
}
