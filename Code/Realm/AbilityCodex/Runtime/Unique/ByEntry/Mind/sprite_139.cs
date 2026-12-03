using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SuggestionSystem : AbilitySystem
    {
        internal SuggestionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 第一次是「后退」，第二次落在同一颗脑子里就变成「站住」
            bool obey = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.5f);
            // 一句「后退」落进脑子，人是真的会退两步
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);

            if (obey)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2.5f + pCtx.Stage);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
