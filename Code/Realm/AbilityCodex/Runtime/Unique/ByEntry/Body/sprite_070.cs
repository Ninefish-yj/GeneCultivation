
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SelfMendSystem : AbilitySystem
    {
        internal SelfMendSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
