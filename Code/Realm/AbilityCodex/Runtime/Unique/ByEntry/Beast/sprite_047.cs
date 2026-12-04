using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WolfPactSystem : AbilitySystem
    {
        internal WolfPactSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool bloodied = pCtx.Caster.getHealthRatio() < 0.5f;

            // 越见血，围拢来的狼越多
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                bloodied ? 3 : 1 + pCtx.Stage / 2, pCtx.Center);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);

            if (bloodied)
            {
                // 血战：狼群扑上去撕，他自己也快分不清人和狼
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f + pCtx.Stage * 0.4f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage * 0.5f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.2f);
        }
    }
}
