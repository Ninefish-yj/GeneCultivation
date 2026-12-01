
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RevivalHerbSystem : AbilitySystem
    {
        internal RevivalHerbSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 催生一株吊命的草：先把最急的那口气续上
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.15f));
            bool patient = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = patient ? pCtx.Target.current_position : pCtx.Center;
            float radius = patient ? 2.2f : Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + missing * 0.12f)
                    + pCtx.Caster.getMaxHealth() * 0.015f);
            // 灵草扎根，短时间内护住心脉
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage);
            if (patient && pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 1.5f);
        }
    }
}
