using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>薪火（第二律）：以自身为薪。承用者命中敌人时，脚下腾起一片跟身火场，
    /// 场内持续受灼；代价是承用者自己的体温与血，每次显化自扣一份。</summary>
    internal sealed class SelfKindlingSystem : AbilitySystem
    {
        private const float SelfCostRatio = 0.02f;
        private const float TriggerCooldown = 4f;
        private const float TickEvery = 0.75f;

        internal SelfKindlingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：气血不足时不显化，斩断承用进入烬期；反噬口径「体温扣空，火场反卷，先烧自己」：斩断同时反卷一记到本人。
            if (!SeverTryPay(pCtx, SelfCostRatio))
            {
                AbilityKit.ApplyBacklash(caster, pCtx.Entry);
                return;
            }

            PayPassiveCost(caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            // 火场以承用者为心铺开（六阶以下不构成领域，只是较大的落点）。
            var selfCtx = new AbilityCastContext(
                caster, pVictim, caster.current_position,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(selfCtx,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 3.0f),
                3.0f * durMul,
                TickEvery);

            AbilityKit.AreaDamage(caster, selfCtx.Center, 3.0f,
                AbilityKit.DamageOf(caster, pCtx.Entry) * 0.08f * dmgMul);
            AbilityKit.AreaStatus(caster, selfCtx.Center, 3.0f,
                "burning", pCtx.Entry.StatusDuration * 0.6f * durMul);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "burning", 1.6f);
        }
    }
}
