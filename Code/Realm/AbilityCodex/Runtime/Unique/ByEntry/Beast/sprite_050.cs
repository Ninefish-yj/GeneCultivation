using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BoarChargeSystem : AbilitySystem
    {
        internal BoarChargeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 0f;
            // 冲起来才有分量，原地起不了势
            bool charged = dist > 3.5f;

            AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                damage * ((charged ? 0.3f : 0.2f) + pCtx.Stage * 0.05f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, charged ? 2.6f : 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.3f);

            // 冲撞的反震落在肩背上，撞得越狠越僵
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
