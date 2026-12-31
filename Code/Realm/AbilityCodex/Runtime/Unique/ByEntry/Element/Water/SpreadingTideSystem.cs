using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>漫潮（第五律）：一处满，处处漫。承用者命中时在目标处铺开一片向外漫开的浅潮，
    /// 地面留下淤泥，一片地方很久踩不实。</summary>
    internal sealed class SpreadingTideSystem : AbilitySystem
    {
        private const float TickEvery = 1.0f;
        private const float TriggerCooldown = 9f;
        private const float FieldSeconds = 4f;

        internal SpreadingTideSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            SeverRecord(pCtx);
            Actor caster = pCtx.Caster;
            Vector2 center = pVictim.current_position;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 2.5f, 4.5f);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            AbilityKit.Terrain(caster, center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.75f);

            var fieldCtx = new AbilityCastContext(
                caster, pVictim, center,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(fieldCtx, radius, FieldSeconds * durMul, TickEvery);

            AbilityKit.AreaDamage(caster, center, radius, damage * 0.12f * dmgMul);
            AbilityKit.AreaStatus(caster, center, radius, "slowness", pCtx.Entry.StatusDuration * durMul);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "slowness", 2f);
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            // 收尾：漫到尽头的一次回卷，淤泥沉下来。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }
}