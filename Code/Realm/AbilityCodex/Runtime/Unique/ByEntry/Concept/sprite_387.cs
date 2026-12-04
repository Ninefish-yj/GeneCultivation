
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WorldRewriteSystem : AbilitySystem
    {
        internal WorldRewriteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 6.5f);
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.85f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);

            if (pCtx.Target != null)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.3f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
