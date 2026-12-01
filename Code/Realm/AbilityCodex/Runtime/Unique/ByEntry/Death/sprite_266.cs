
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ShadowSystem : AbilitySystem
    {
        internal ShadowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f);
            float gap = Vector2.Distance(pCtx.Caster.current_position, pCtx.Center);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage);
            // 离得远就化为暗影挪过去；贴脸则在原地布下阴影拖住敌人
            if (gap > 2.5f)
            {
                AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }
            else
            {
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }
    }
}
