
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ProphecySystem : AbilitySystem
    {
        internal ProphecySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool foreseen = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!foreseen)
            {
                // 立下预言：先标注"注定"，本次不结算。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                return;
            }
            // 预言应验：三步之内必跌。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (0.28f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
