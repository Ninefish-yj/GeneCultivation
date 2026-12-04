
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SpatialPrisonerSystem : AbilitySystem
    {
        internal SpatialPrisonerSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);

            if (hasTarget)
            {
                // 盒子合拢时先把里面的人推得离原位一截
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            }
            else
            {
                // 空盒子：自己得一直维持，耗得站不稳
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            // 盒子撑不住了：绷紧的空间炸开，里面的人被轰出去
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }
}
