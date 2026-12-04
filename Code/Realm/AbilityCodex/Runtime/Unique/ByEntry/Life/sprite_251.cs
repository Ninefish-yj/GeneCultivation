
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MyriadVinesSystem : AbilitySystem
    {
        internal MyriadVinesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.12f), 1.4f, 9f);
            // 一片区域变成荆棘牢笼
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.8f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            if (pCtx.Target != null && pCtx.Target.isAlive())
            {
                // 牢笼合拢时先把中央那人单独缠死
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 1.8f, "stunned", 1f);
            }
            if (pCtx.Stage >= 3)
                // 催生万藤耗尽体力，用后瘫软
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
        }
    }
}
