
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RejuvenationSystem : AbilitySystem
    {
        internal RejuvenationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 返老还童：伤得越重，回春的幅度越大
            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.28f) * (1f + pCtx.Stage * 0.06f));
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            Vector2 at = hasTarget ? pCtx.Target.current_position : pCtx.Center;
            float radius = hasTarget ? 2.2f : Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + missing * 0.10f));
            if (hasTarget || pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            if (missing > 0.6f)
                // 起死回生的那口气：短时间的亢奋
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }
}
