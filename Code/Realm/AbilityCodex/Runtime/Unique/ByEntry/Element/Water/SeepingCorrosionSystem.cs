using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>渗蚀（第三律）：水不必破物，渗进去就够。承用者命中时涌出一波渗着寒意的水汽，
    /// 推开目标、削其力，也把人泡软。</summary>
    internal sealed class SeepingCorrosionSystem : AbilitySystem
    {
        private const float WeakSeconds = 2.5f;
        private const float PushCells = 1.0f;
        private const float TriggerCooldown = 3.5f;
        private const float TriggerRadius = 1.8f;

        internal SeepingCorrosionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            SeverRecord(pCtx);
            Actor caster = pCtx.Caster;
            Vector2 center = pVictim.current_position;
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, TriggerRadius, damage * 0.15f * dmgMul);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "slowness", pCtx.Entry.StatusDuration * durMul);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "weakened", WeakSeconds * durMul);
            AbilityKit.Knockback(caster, center, TriggerRadius, PushCells);
        }
    }
}