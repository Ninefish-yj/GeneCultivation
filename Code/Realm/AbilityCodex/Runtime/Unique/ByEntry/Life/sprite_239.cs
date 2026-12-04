
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SporesSystem : AbilitySystem
    {
        internal SporesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.12f), 1.2f, 8f);
            // 孢子是持续场地，伤害与寄生都靠 OnTick 结算
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.9f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.8f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                // 孢子不分敌我，他自己也吸了不少
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            if (pCtx.Stage >= 2 && (1f - pCtx.Caster.getHealthRatio()) > 0.5f)
            {
                // 菌丝反向滋养宿主，但只在重伤时才能被吸收
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.012f);
            }
        }
    }
}
