
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S197System : AbilitySystem
    {
        internal S197System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f), "stunned", 0.9f);
        }
    }
}
