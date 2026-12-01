
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PositionSwapSystem : AbilitySystem
    {
        internal PositionSwapSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            try { AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S174] swap " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
