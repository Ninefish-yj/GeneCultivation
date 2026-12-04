
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NetherFlameSystem : AbilitySystem
    {
        internal NetherFlameSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 冥火落地成域，烧的是生命本源
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            // 身上已有火种的目标会被冥火一并引燃
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.2f);
            else if (pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius * 0.9f, "burning", 1.2f);
        }
    }
}
