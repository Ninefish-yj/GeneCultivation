using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>焚风（第三律）：承用者的攻击命中时掀起一轮灼热气浪，
    /// 点燃目标、削其力，并把人推开半步。</summary>
    internal sealed class BurningWindSystem : AbilitySystem
    {
        private const float WeakSeconds = 2.5f;
        private const float PushCells = 1.0f;
        private const float TriggerCooldown = 3.5f;
        private const float TriggerRadius = 1.8f;

        internal BurningWindSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            Actor caster = pCtx.Caster;
            Vector2 center = pVictim.current_position;
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, TriggerRadius, damage * 0.15f);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "burning", pCtx.Entry.StatusDuration);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "weakened", WeakSeconds);
            AbilityKit.Knockback(caster, center, TriggerRadius, PushCells);
        }
    }
}
