
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S081System : AbilitySystem
    {
        internal S081System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.45f, 1.2f, 3f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked) AbilityKit.Mark(pCtx, pCtx.Target);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.34f + pCtx.Stage * 0.08f) * (marked ? 1.8f : 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
