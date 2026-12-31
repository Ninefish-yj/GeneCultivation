using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>倾天（第七律）：天亦可倾。承用者命中时，自上而下的全域大潮栽落，
    /// 落地即成泥沼，人被冲开也被浸住；这一律最容易枯律，每次显化自付一份气血。</summary>
    internal sealed class SkyfallDelugeSystem : AbilitySystem
    {
        private const float PushCells = 1.5f;
        private const float TriggerCooldown = 6f;
        private const float TriggerRadius = 2.5f;
        private const float SelfCostRatio = 0.02f;

        internal SkyfallDelugeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：气血不足时不显化，斩断承用进入涸期。
            if (!SeverTryPay(pCtx, SelfCostRatio)) return;

            Actor caster = pCtx.Caster;
            PayPassiveCost(caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            Vector2 center = pVictim.current_position;
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.AreaDamage(caster, center, TriggerRadius, damage * 0.3f * dmgMul);
            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.85f);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "slowness", pCtx.Entry.StatusDuration * durMul);
            AbilityKit.Knockback(caster, center, TriggerRadius, PushCells);
        }
    }
}