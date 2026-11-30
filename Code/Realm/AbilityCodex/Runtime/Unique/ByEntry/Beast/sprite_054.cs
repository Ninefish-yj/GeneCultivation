
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S054System : AbilitySystem
    {
        internal S054System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f));
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
        }
    }
}
