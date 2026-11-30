
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S151System : AbilitySystem
    {
        internal S151System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!linked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
