
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HeatEdgeSystem : AbilitySystem
    {
        internal HeatEdgeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 高温刃：预热过的刃口再斩会二次爆燃
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            bool preheated = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (preheated ? 0.38f : 0.22f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.1f);
        }
    }
}
