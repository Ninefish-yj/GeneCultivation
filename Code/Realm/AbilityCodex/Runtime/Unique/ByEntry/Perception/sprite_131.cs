
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class OmniscientEyeSystem : AbilitySystem
    {
        internal OmniscientEyeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 9f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 过去、现在、未来一起展开：先铺场，再把这块地的"底"改写。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.35f);

            // 第一段：把"最该被看见的那一个"单独记下来。
            bool read = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !read) AbilityKit.Mark(pCtx, pCtx.Target);
            if (!read) return;

            // 第二段：三种时间同时压过去，人连该防哪一面都不知道。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 0.8f);
        }
    }
}
