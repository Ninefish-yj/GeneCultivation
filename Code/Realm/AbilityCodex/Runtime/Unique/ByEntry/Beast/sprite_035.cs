using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EagleEyeSystem : AbilitySystem
    {
        internal EagleEyeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.6f);

            if (dist > 4f)
            {
                // 远距：视线锐利，锁定后由下一次出手收线
                if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                {
                    AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, damage * 0.16f);
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "weakened", 2f + pCtx.Stage);
                }
                else
                {
                    AbilityKit.Mark(pCtx, pCtx.Target);
                }
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            }
            else
            {
                // 贴脸：视野窄如管，反而迟钝，只能靠本能的闪避
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }
        }
    }
}
