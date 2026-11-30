
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S207System : AbilitySystem
    {
        internal S207System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool foreseen = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!foreseen)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f));
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            }
            if (pCtx.Stage >= 2 && foreseen)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
