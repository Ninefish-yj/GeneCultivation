
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CauseSightSystem : AbilitySystem
    {
        internal CauseSightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            // 第一段：看见"推开这扇门会被射中"，于是先把这条因果记下来。
            bool foreseen = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !foreseen) AbilityKit.Mark(pCtx, pCtx.Target);
            if (!foreseen) return;

            // 第二段：把即将发生的那一步提前掐掉——他自己先退开，对方扑空。
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }
}
