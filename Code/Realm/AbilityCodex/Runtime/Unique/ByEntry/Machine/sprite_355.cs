
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FoundrySystem : AbilitySystem
    {
        internal FoundrySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 熔铸：先泼一滩铁水，池子持续灼烧
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
            if (pCtx.Target != null)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 1.6f, "burning", 1.5f);
        }
    }
}
