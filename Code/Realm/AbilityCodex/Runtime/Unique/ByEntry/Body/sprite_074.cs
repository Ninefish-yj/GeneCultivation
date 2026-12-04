
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>铁胃：吞得下炭火与毒物，胃里翻搅后吐出一片酸雾。</summary>
    internal sealed class IronStomachSystem : AbilitySystem
    {
        internal IronStomachSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);

            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.07f + missing * 0.12f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage * 0.8f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.6f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 2f + pCtx.Stage);

            // 饿极了反而吐得更凶（血量分支，非 Stage）
            if (missing > 0.5f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1f);
        }
    }
}
