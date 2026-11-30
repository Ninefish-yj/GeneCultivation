
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S051System : AbilitySystem
    {
        internal S051System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool caught = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            if (!caught)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.17f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f);
        }
    }
}
