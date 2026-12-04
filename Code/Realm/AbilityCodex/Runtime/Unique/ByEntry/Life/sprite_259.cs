
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EverlastingSystem : AbilitySystem
    {
        internal EverlastingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 生机如潮扩散，土地本身被改写
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center,
                AbilityKit.ElementOf(pCtx.Entry.Series), 1.3f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.5f, 1f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.09f + missing * 0.05f));
            // 疯长的草木把脚下锁死
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.4f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                // 生机反噬：他自己的生气被抽走
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 9f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.008f);
        }
    }
}
