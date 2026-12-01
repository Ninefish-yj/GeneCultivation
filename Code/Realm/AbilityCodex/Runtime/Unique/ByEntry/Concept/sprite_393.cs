
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NothingnessSystem : AbilitySystem
    {
        internal NothingnessSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool erased = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!erased)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.4f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
        }
    }
}
