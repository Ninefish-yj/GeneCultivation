
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TrueNameSystem : AbilitySystem
    {
        internal TrueNameSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            bool named = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!named)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                return;
            }

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }
}
