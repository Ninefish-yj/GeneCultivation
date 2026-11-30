
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S009System : AbilitySystem
    {
        internal S009System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
