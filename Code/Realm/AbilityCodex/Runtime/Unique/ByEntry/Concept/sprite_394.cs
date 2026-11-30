
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CausalitySystem : AbilitySystem
    {
        internal CausalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.06f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
