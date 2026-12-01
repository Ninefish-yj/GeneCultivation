
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PolarityReverseSystem : AbilitySystem
    {
        internal PolarityReverseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 磁极反转：先把周围站位打乱，再按反转后的斥力推开
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            int flipped = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 12);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, flipped > 0 ? 2.4f : 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
        }
    }
}
