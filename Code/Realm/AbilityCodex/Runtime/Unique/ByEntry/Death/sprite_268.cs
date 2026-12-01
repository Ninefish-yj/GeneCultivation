
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeathEyeSystem : AbilitySystem
    {
        internal DeathEyeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 看见死期之兆：标记目标，看破其破绽
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Target != null && Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position) < 4f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            else
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }
    }
}
