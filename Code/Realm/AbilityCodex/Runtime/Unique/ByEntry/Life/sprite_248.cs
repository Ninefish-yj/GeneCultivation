
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GroupHealSystem : AbilitySystem
    {
        internal GroupHealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
        }
    }
}
