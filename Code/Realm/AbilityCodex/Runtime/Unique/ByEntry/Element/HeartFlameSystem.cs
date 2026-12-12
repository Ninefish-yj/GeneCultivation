using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>心火（第六律）：内燃自身换一段时间，期间每次出手都带火；代价按年扣。</summary>
    internal sealed class HeartFlameSystem : AbilitySystem
    {
        private const float HitBurnSeconds = 2.5f;
        private const float HitBurnMul = 0.18f;

        internal HeartFlameSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(pCtx.Entry.Duration, 4f, 20f));
        }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || pVictim == null || !pVictim.isAlive()) return;
            Vector2 at = pVictim.current_position;
            AbilityKit.AreaStatus(pCtx.Caster, at, 1.4f, "burning", HitBurnSeconds);
            AbilityKit.AreaDamage(pCtx.Caster, at, 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * HitBurnMul);
        }
    }
}
