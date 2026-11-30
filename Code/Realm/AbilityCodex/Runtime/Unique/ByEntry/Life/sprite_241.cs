
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S241System : AbilitySystem
    {
        internal S241System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                        AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                if (pCtx.Stage >= 3)
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }
}
