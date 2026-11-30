
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S117System : AbilitySystem
    {
        internal S117System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
