using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>引火（第一律）：单体点燃，命中处留余温；余温未散时再点一次，前账直接爆开。</summary>
    internal sealed class EmberTouchSystem : AbilitySystem
    {
        internal EmberTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor victim = pCtx.Target;
            Vector2 center = victim != null && victim.isAlive()
                ? victim.current_position
                : pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 3f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            bool rekindle = victim != null && AbilityKit.ConsumeMark(pCtx, victim);
            if (rekindle)
            {
                // 复燃：上一次没烧完的部分一次爆开，火更久。
                AbilityKit.AreaDamage(pCtx.Caster, center, radius, damage * 1.9f);
                AbilityKit.AreaStatus(pCtx.Caster, center, radius, "burning", 4.5f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, center, radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, center, radius, "burning", pCtx.Entry.StatusDuration);
            if (victim != null && victim.isAlive()) AbilityKit.Mark(pCtx, victim);
        }
    }
}
