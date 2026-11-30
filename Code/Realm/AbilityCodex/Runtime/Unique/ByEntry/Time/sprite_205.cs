
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeStopSystem : AbilitySystem
    {
        internal TimeStopSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
