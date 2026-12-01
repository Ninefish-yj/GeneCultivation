
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FeastSystem : AbilitySystem
    {
        internal FeastSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool onBody = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = onBody ? pCtx.Target.current_position : pCtx.Center;
            float radius = onBody ? 2.4f : Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 让它体内的储备疯狂燃烧：瘦一圈，力气全无
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "weakened", 4f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.13f + pCtx.Stage * 0.04f));
            // 被烧掉的养分反哺他自己，但饥饿感也一同回来
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }
    }
}
