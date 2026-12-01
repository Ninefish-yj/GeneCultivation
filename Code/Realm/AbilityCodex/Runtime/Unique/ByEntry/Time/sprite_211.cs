
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeBladeSystem : AbilitySystem
    {
        internal TimeBladeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            // 非阶段差异：目标已衰败则光阴刃收割更快，否则只留下迟滞
            bool low = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * ((low ? 0.36f : 0.26f) + pCtx.Stage * 0.09f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.5f);
            if (low)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
