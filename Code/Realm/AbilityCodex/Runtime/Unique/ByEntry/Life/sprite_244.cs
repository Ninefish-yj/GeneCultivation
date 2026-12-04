
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FlourishSystem : AbilitySystem
    {
        internal FlourishSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.15f, 1.4f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 脚印所过之处青草鲜花疯长：这是真的改写地面
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center,
                AbilityKit.ElementOf(pCtx.Entry.Series), 1.1f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.4f, 1f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.09f + missing * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 8f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.9f);
        }
    }
}
