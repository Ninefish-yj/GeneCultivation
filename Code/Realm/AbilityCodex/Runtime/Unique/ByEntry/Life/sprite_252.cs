
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LifeCycleSystem : AbilitySystem
    {
        internal LifeCycleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 伤与愈来回拉扯：一边补，一边还在裂
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + missing * 0.10f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.16f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Target != null && pCtx.Target.isAlive())
                // 把循环套在敌人身上：它的伤口也会反复愈合又裂开
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (missing > 0.55f)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if ((1f - pCtx.Caster.getHealthRatio()) > 0.4f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.008f);
        }
    }
}
