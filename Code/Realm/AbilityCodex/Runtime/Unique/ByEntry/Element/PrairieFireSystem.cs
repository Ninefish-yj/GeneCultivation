using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>燎原（第五律）：一处起火，处处可起火。承用者的重击命中时，
    /// 在目标脚下铺开一片向外索取的火场，落地即成焦土。</summary>
    internal sealed class PrairieFireSystem : AbilitySystem
    {
        private const float TickEvery = 1.0f;
        private const float TriggerCooldown = 9f;
        private const float FieldSeconds = 4f;

        internal PrairieFireSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            Actor caster = pCtx.Caster;
            Vector2 center = pVictim.current_position;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 2.5f, 4.5f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.75f);

            var fieldCtx = new AbilityCastContext(
                caster, pVictim, center,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(fieldCtx, radius, FieldSeconds, TickEvery);

            AbilityKit.AreaDamage(caster, center, radius, damage * 0.12f);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "burning", 2f);
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            // 收尾：烧到最后的一次回卷。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }
}
