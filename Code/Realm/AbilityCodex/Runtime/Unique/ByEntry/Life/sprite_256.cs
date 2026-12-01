
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class VerdantSystem : AbilitySystem
    {
        internal VerdantSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            // 伤口处钻出嫩芽，长成新的皮肤
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.09f + missing * 0.28f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.07f + missing * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage * 0.8f);
            if (missing > 0.55f)
                // 半身木化之后，动作迟了，但也不那么怕疼
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
        }
    }
}
