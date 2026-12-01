using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PantherSpeedSystem : AbilitySystem
    {
        internal PantherSpeedSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 0f;
            // 冲刺距离越长，撞上去的那一下越重
            bool sprint = dist > 3f;

            AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.5f + pCtx.Stage * 0.3f);

            if (sprint)
            {
                // 一串残影掠过，正面撞开
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    damage * (0.14f + pCtx.Stage * 0.02f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.2f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
            }
            else
            {
                // 贴脸起速不了，只能绕着人打转
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
            }

            // 爆发过后双腿酸软
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }
    }
}
