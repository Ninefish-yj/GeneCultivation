using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>引火（第一律）：承用者的攻击命中即点燃，命中处留下余温；
    /// 余温未散时再命中同一目标，上一次没烧完的部分直接爆开。</summary>
    internal sealed class EmberTouchSystem : AbilitySystem
    {
        private const float EmberWindow = 8f;
        private const float RekindleMul = 0.35f;

        internal EmberTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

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

            if (AbilityKit.ConsumeMarkWithin(pCtx, pVictim, EmberWindow))
            {
                // 复燃：上一次没烧完的部分一次爆开，火更久。
                AbilityKit.AreaDamage(pCtx.Caster, center, radius, damage * RekindleMul);
                AbilityKit.AreaStatus(pCtx.Caster, center, radius, "burning", 4.5f * durMul);
                return;
            }

            AbilityKit.AreaStatus(pCtx.Caster, center, radius, "burning", pCtx.Entry.StatusDuration * durMul);
            AbilityKit.Mark(pCtx, pVictim);
        }
    }
}
