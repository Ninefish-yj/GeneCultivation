
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BlankSpaceSystem : AbilitySystem
    {
        internal BlankSpaceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 5.5f);
            bool skipped = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 strikeAt = pCtx.Target != null ? pCtx.Target.current_position : pCtx.Center;

            if (skipped)
            {
                AbilityKit.AreaDamage(pCtx.Caster, strikeAt, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.04f));
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Caster.getHealthRatio() > 0.7f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
        }
    }
}
