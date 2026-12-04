
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IronFlowSystem : AbilitySystem
    {
        internal IronFlowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 铁流：金属短暂流态化，先定住再推开，随后持续拖慢
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.6f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            bool thin = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (thin ? 0.05f : 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.9f);
        }
    }
}
