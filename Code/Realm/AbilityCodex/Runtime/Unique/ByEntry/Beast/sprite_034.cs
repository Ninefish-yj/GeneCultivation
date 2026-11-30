using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TigerRoarSystem : AbilitySystem
    {
        internal TigerRoarSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 越凶猛的敌人（气血越盛）越易被这一啸压服
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0f;
            bool fierce = targetHp >= 0.7f;
            float stun = (fierce ? 2.0f : 1.1f) + pCtx.Stage * 0.25f;

            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.0f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", stun);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (fierce ? 0.22f : 0.12f));

            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                // 啸声磨人性：每吼一次，他自己先虚一分
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.25f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
        }
    }
}
