
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NarrowSpaceSystem : AbilitySystem
    {
        internal NarrowSpaceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 把一片空间压窄：两壁真的挤拢，人会被夹着挪位
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.4f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hasTarget ? 1.5f : 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);

            if (hasTarget)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.6f);
            else
            {
                // 开阔地压不窄：收不拢的空间反弹回来，他自己胸口发闷
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.6f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
        }
    }
}
