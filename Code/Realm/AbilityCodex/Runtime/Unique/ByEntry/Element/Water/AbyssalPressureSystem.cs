using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>沉渊（第六律）：最沉的水，压在活人身上。承用者以寿数为引在体内聚成一渊，
    /// 每次出手都带沉劲；代价按年扣，折成每次显化的气血损耗。</summary>
    internal sealed class AbyssalPressureSystem : AbilitySystem
    {
        private const float HitSlowSeconds = 2.5f;
        private const float HitSinkMul = 0.12f;
        private const float TriggerCooldown = 2f;
        private const float SelfCostRatio = 0.015f;

        internal AbyssalPressureSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：气血（寿数折算）不足时不显化，斩断承用进入涸期。
            if (!SeverTryPay(pCtx, SelfCostRatio)) return;

            PayPassiveCost(pCtx.Caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            Vector2 at = pVictim.current_position;
            AbilityKit.AreaStatus(pCtx.Caster, at, 1.4f, "slowness", HitSlowSeconds * durMul);
            AbilityKit.AreaDamage(pCtx.Caster, at, 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * HitSinkMul * dmgMul);
        }
    }
}