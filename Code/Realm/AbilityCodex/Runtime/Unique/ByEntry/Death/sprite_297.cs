
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EndOfAllThingsSystem : AbilitySystem
    {
        internal EndOfAllThingsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.6f, 2.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 万物终结：把这一片土地本身改写成死地
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.9f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1.2f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            // 生机旺盛者在终结之地上被压得动不了，衰败者则直接崩解
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.6f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f);
            else
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.5f);
        }
    }
}
