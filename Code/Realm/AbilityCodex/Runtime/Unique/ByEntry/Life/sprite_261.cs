
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FountainOfLifeSystem : AbilitySystem
    {
        internal FountainOfLifeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.95f + pCtx.Stage * 0.05f), 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 点地涌泉：泉水是一口持续冒出来的活水
            AbilityKit.SpawnField(pCtx, radius, 5.5f + pCtx.Stage * 0.4f, 0.7f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.10f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.05f));
            // 泉水浸透地面，踩进去的人脚都是沉的
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.6f + pCtx.Stage * 0.4f);
            if (missing > 0.5f)
                // 渴到极点时泉眼会喷得更猛
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            if (pCtx.Stage >= 2 && (1f - pCtx.Caster.getHealthRatio()) > 0.4f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.006f);
        }
    }
}
