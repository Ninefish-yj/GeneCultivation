using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>引露（第一律）：凡含湿者，皆可被一指认下。承用者的攻击命中即浸湿目标、留下水痕；
    /// 水痕未干时再点同一目标，上一次没化开的湿意一并荡开。</summary>
    internal sealed class DewTouchSystem : AbilitySystem
    {
        private const float DewWindow = 8f;
        private const float SpreadMul = 0.35f;

        internal DewTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            if (!SeverMayManifest(pCtx)) return;

            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);
            Vector2 center = pVictim.current_position;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 2.4f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * dmgMul;

            if (AbilityKit.ConsumeMarkWithin(pCtx, pVictim, DewWindow))
            {
                // 荡开：上一次留下的湿意一次化开，滞得更久。
                AbilityKit.AreaDamage(pCtx.Caster, center, radius, damage * SpreadMul);
                AbilityKit.AreaStatus(pCtx.Caster, center, radius, "slowness", 4.5f * durMul);
                return;
            }

            AbilityKit.AreaStatus(pCtx.Caster, center, radius, "slowness", pCtx.Entry.StatusDuration * durMul);
            AbilityKit.Mark(pCtx, pVictim);
        }
    }
}