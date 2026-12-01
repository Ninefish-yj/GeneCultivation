using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TigerPounceSystem : AbilitySystem
    {
        internal TigerPounceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 1f;
            bool execute = targetHp < 0.45f;

            // 伏身、蓄势、整只人扑出去，全都押在这一扑
            AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);

            if (execute)
            {
                // 目标已是残躯：一爪扼住要害
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    damage * (0.24f + pCtx.Stage * 0.08f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.3f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            else
            {
                // 对方还稳着：这一扑只撕开一道口子
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.Mark(pCtx, pCtx.Target);
            }

            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, execute ? 1.8f : 1.2f);
            // 扑空或得手，事后都虚得像大病一场
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f + pCtx.Stage);
        }
    }
}
