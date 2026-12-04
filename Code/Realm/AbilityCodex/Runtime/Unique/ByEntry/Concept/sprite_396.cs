
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EverythingHasAPriceSystem : AbilitySystem
    {
        internal EverythingHasAPriceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);

            if (pCtx.Target != null)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
            }
        }
    }
}
