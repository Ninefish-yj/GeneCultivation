
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S208System : AbilitySystem
    {
        internal S208System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool detonated = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!detonated)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.SpawnField(pCtx, radius * 0.85f, 2.5f, 0.9f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.08f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
        }
    }
}
