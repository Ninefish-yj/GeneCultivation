
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HealingLightSystem : AbilitySystem
    {
        internal HealingLightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 掌心的光铺开成一片持续治疗场
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 0.8f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.5f);
            if (pCtx.Target != null && pCtx.Target.isAlive())
                // 光照到的人，眼睛一时睁不开
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 2.4f, "weakened", 2f + pCtx.Stage * 0.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
