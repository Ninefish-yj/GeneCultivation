
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReflectionSystem : AbilitySystem
    {
        internal ReflectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            bool mirrored = pCtx.Target != null && pCtx.Target.isAlive();
            if (mirrored)
            {
                float ratio = pCtx.Target.getHealthRatio();
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + ratio * 0.05f));
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + ratio * 2f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", mirrored ? 2.5f : 1.2f);
        }
    }
}
