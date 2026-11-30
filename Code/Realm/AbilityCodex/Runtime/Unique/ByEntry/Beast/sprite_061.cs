
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S061System : AbilitySystem
    {
        internal S061System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f);
        }
    }
}
