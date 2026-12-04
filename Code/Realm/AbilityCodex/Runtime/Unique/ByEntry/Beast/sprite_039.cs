using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SnakeVenomSystem : AbilitySystem
    {
        internal SnakeVenomSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 蛊毒蔓延成一片，OnTick 里持续结算
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.08f);
            AbilityKit.Mark(pCtx, pCtx.Target);

            // 蛊在他自己体内也循环：中气不足时压不住，反受其害
            if (pCtx.Caster.getHealthRatio() < 0.55f)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f + pCtx.Stage * 0.5f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
        }
    }
}
