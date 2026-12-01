
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AllIntoOneSystem : AbilitySystem
    {
        internal AllIntoOneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 2f, 9f);
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 20);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            int pushed = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            if (pushed > 0)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 2.5f);
        }
    }
}
