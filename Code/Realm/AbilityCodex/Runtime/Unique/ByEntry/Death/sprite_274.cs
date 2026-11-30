
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S274System : AbilitySystem
    {
        internal S274System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            float leeched = pCtx.Caster.getMaxHealth() * (0.02f + pCtx.Stage * 0.012f);
            AbilityKit.SelfHeal(pCtx.Caster, leeched);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }
    }
}
