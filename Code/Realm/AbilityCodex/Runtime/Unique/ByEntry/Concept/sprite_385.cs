
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeprivationSystem : AbilitySystem
    {
        internal DeprivationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            bool intact = pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.6f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", intact ? 6f : 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.4f);

            if (intact)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
        }
    }
}
