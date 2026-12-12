using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>熔骨（第四律）：极窄一线、极高热，热足够时阻隔不算阻隔。</summary>
    internal sealed class MeltBoneSystem : AbilitySystem
    {
        private const float PierceMul = 1.8f;
        private const float BreakSeconds = 3f;

        internal MeltBoneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            Actor victim = pCtx.Target;
            Vector2 center = victim != null && victim.isAlive()
                ? victim.current_position
                : pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 2.2f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry) * PierceMul;

            AbilityKit.AreaDamage(caster, center, radius, damage);
            // 贯入处的防具与护盾失效，用破防（weakened）近似表达。
            AbilityKit.AreaStatus(caster, center, radius, "weakened", BreakSeconds);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
        }
    }
}
