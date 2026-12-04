
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class UnderworldgateSystem : AbilitySystem
    {
        internal UnderworldgateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 冥界之门：地面裂开成域，靠近者被拖入门中
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            // 生机旺盛者能在门边撑住，被拖入更深的只是那些本就衰败的人
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.7f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            else
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.15f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius * 0.9f, "slowness", 1.4f);
        }
    }
}
