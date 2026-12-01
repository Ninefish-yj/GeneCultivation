
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AlloySkinSystem : AbilitySystem
    {
        internal AlloySkinSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "slowness", 2f);
            if (pCtx.Caster.getHealthRatio() < 0.35f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
