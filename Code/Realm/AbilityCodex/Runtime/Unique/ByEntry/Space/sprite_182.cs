
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DimensionalWallSystem : AbilitySystem
    {
        internal DimensionalWallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.4f, 1f);

            if (hasTarget)
            {
                // 壁立在敌人与本体之间：撞上来的人被次元壁顶开
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            }
            else
            {
                // 无人来袭：壁面绷得太紧，反而从内部压得他头痛
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.4f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1.2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage,
                hasTarget ? 0.78f : 0.66f, hasTarget ? 0.08f : 0.04f);
        }
    }
}
