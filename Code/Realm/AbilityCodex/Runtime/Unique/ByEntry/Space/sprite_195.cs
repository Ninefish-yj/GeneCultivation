
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MisplaceSystem : AbilitySystem
    {
        internal MisplaceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 把自己身边那一小块空间的"落点"拧歪：打过来的东西会落在别处
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.4f, 1f);

            if (hasTarget)
            {
                // 落点被转走，攻击顺着歪掉的空间滑到旁边
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.8f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.1f);
            }
            else
            {
                // 没人攻击时只能白白撑着，空间感被自己拧乱
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 落点被转移：大部分伤害根本没落在他身上
            bool steady = pCtx.Target != null && pCtx.Target.isAlive();
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage,
                steady ? 0.28f : 0.5f, steady ? 0.12f : 0.06f);
        }
    }
}
