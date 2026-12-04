
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MyceliumSystem : AbilitySystem
    {
        internal MyceliumSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            // 菌丝无声铺开，成一张能感知也能束缚的网
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.8f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Target != null && pCtx.Target.isAlive())
                // 踩上去的人位置就暴露了
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                // 菌丝也侵蚀他自己
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1f);
        }
    }
}
