using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class OwlSilenceSystem : AbilitySystem
    {
        internal OwlSilenceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);

            if (dist < 2.5f)
            {
                // 已经贴到背后：无声的一下比什么都快
                if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                    AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    damage * (0.22f + pCtx.Stage * 0.05f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.2f);
            }
            else
            {
                // 还隔着距离：贴着地面潜行过去，衣服擦墙都不出声
                AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
            }

            // 声带也一起哑了，喊不出声
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.5f);
        }
    }
}
