using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HoundNoseSystem : AbilitySystem
    {
        internal HoundNoseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool tracked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            if (!tracked)
            {
                // 先在地面嗅出气味痕迹
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f + pCtx.Stage);
                // 味道还新，循着痕迹直接扑上去
                if (dist < 6f)
                    AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
                return;
            }

            // 气味已锁死：不再犹疑，直取
            AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);

            if (pCtx.Caster.getHealthRatio() > 0.7f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.4f);
        }
    }
}
