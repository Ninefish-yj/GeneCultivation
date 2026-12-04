
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ContractSealSystem : AbilitySystem
    {
        internal ContractSealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.5f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f + pCtx.Stage * 0.4f);
            if (pCtx.Target != null)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f);
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
            }
        }
    }
}
