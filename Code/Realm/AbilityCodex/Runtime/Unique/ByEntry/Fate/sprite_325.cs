
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AllInSystem : AbilitySystem
    {
        internal AllInSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.20f + missing * 0.45f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f + missing);
            AbilityKit.Mark(pCtx, pCtx.Target);
            if (missing > 0.6f)
            {
                // 押上性命的一击：余波把四周统统震开。
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            }
        }
    }
}
