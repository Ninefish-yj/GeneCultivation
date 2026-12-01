
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PredestinationSystem : AbilitySystem
    {
        internal PredestinationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool doomed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.5f);
            if (!doomed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.05f);
                return;
            }
            // 命定成立：他接下来的这一手注定落空。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.18f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
