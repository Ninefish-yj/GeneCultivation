
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AnalysisSystem : AbilitySystem
    {
        internal AnalysisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.03f));

            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            }
        }
    }
}
