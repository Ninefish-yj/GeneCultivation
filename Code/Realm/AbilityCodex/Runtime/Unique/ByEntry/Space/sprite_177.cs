
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SpatialBladeSystem : AbilitySystem
    {
        internal SpatialBladeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4.8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 空间刃直接把那一小块空间切开，护甲再多也拦不住
            if (hasTarget && pCtx.Target.getHealthRatio() < 0.35f)
            {
                // 已经见骨的对手：刃锋顺着旧痕切下去，连人带甲一起断开
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, radius, damage * 0.62f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, radius, "stunned", 1.4f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Target.current_position, radius, 1.2f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.4f);
                // 被切开的伤口边缘持续错位，动作发滞
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.2f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.8f);

            // 切割空间反噬经脉：胳膊先被"割"了一道
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.6f);
        }
    }
}
