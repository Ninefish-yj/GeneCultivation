
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EmpSystem : AbilitySystem
    {
        internal EmpSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.25f + pCtx.Stage * 0.08f), 1.5f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }
}
