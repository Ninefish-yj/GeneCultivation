
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S317System : AbilitySystem
    {
        internal S317System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            int roll = Random.Range(0, 3);
            if (roll == 0) AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            else if (roll == 1) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            else AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 0.9f);
        }
    }
}
