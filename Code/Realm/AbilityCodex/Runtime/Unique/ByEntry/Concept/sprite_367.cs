
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BlankSystem : AbilitySystem
    {
        internal BlankSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.5f);

            if (pCtx.Caster.getHealthRatio() < 0.6f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            }
        }
    }
}
