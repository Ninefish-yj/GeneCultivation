using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>心火（第六律）：最耐烧的燃料是活人的心。承用者以自身为薪，
    /// 每次出手都带火；代价按年扣，折成每次显化的气血损耗。</summary>
    internal sealed class HeartFlameSystem : AbilitySystem
    {
        private const float HitBurnSeconds = 2.5f;
        private const float HitBurnMul = 0.12f;
        private const float TriggerCooldown = 2f;
        private const float SelfCostRatio = 0.015f;

        internal HeartFlameSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            PayPassiveCost(pCtx.Caster, SelfCostRatio);

            Vector2 at = pVictim.current_position;
            AbilityKit.AreaStatus(pCtx.Caster, at, 1.4f, "burning", HitBurnSeconds);
            AbilityKit.AreaDamage(pCtx.Caster, at, 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * HitBurnMul);
        }
    }
}
