
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StaunchSystem : AbilitySystem
    {
        internal StaunchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 凝血先救自己：失血越多，凝得越急
            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.10f + missing * 0.18f) * (1f + pCtx.Stage * 0.1f));
            bool onWound = pCtx.Target != null && pCtx.Target.isAlive();
            Vector2 at = onWound ? pCtx.Target.current_position : pCtx.Center;
            float radius = onWound ? 2.2f : Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (onWound ? 0.14f : 0.10f));
            if (onWound)
            {
                // 血止住了，但那人也僵住了半边身子
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slow", 2f + pCtx.Stage * 0.5f);
            }
            else
            {
                // 只给自己凝血，副作用是血液变稠、四肢发麻
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            }
        }
    }
}
