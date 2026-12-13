using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>焚天（第七律）：天亦可燃。承用者命中时，天火自目标头顶落下，
    /// 落地成焦土，人被推开也被点燃；这一律最容易失律，每次显化自付一份气血。</summary>
    internal sealed class SkyBurnSystem : AbilitySystem
    {
        private const float PushCells = 1.5f;
        private const float TriggerCooldown = 6f;
        private const float TriggerRadius = 2.5f;
        private const float SelfCostRatio = 0.02f;

        internal SkyBurnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            Actor caster = pCtx.Caster;
            PayPassiveCost(caster, SelfCostRatio);

            Vector2 center = pVictim.current_position;
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, TriggerRadius, damage * 0.3f);
            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.85f);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "burning", pCtx.Entry.StatusDuration);
            AbilityKit.Knockback(caster, center, TriggerRadius, PushCells);
        }
    }
}
