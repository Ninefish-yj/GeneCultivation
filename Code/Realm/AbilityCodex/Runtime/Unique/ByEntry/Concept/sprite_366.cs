
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RefractionSystem : AbilitySystem
    {
        internal RefractionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f + pCtx.Stage * 0.6f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 14);

            float dist = pCtx.Target != null
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;
            if (dist < 3f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            }
        }
    }
}
