using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>燎原（第五律）：大范围火场，随时间向外索取，落地即成焦土。</summary>
    internal sealed class PrairieFireSystem : AbilitySystem
    {
        private const float TickEvery = 1.0f;

        internal PrairieFireSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            Vector2 center = pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 3f, 7f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.75f);
            AbilityKit.SpawnField(pCtx, radius, Mathf.Clamp(pCtx.Entry.Duration, 4f, 10f), TickEvery);
            AbilityKit.AreaDamage(caster, center, radius, damage * 0.5f);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "burning", 2f);
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            // 收尾：烧到最后的一次回卷。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }
}
