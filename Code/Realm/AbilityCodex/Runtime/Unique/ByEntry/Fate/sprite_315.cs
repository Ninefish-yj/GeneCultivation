
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FateWeavingSystem : AbilitySystem
    {
        internal FateWeavingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
            // 命运线重排：场上单位被重新编织到别处。
            int rewoven = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            if (rewoven > 0)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 0.8f);
        }
    }
}
