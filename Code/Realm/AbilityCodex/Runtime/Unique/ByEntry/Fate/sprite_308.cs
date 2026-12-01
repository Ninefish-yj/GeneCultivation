
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LuckCashInSystem : AbilitySystem
    {
        internal LuckCashInSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float max = pCtx.Caster.getMaxHealth();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            // 越是被逼到绝境，兑现的好运越猛。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.18f));
            if (missing > 0.5f)
                AbilityKit.SelfHeal(pCtx.Caster, max * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }
    }
}
