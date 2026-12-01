
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ParadoxSystem : AbilitySystem
    {
        internal ParadoxSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);

            if (pCtx.Target != null)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
                if (pCtx.Stage >= 2 && AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                {
                    AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                        AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                }
            }
            AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f);
        }
    }
}
