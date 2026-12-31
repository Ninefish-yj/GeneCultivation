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
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：气血（寿数折算）不足时不显化，斩断承用进入烬期。
            if (!SeverTryPay(pCtx, SelfCostRatio)) return;

            PayPassiveCost(pCtx.Caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            Vector2 at = pVictim.current_position;
            AbilityKit.AreaStatus(pCtx.Caster, at, 1.4f, "burning", HitBurnSeconds * durMul);
            AbilityKit.AreaDamage(pCtx.Caster, at, 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * HitBurnMul * dmgMul);
        }
    }
}
