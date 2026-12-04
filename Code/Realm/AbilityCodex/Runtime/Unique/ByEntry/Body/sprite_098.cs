using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>轮回身：濒死时重塑回壮年巅峰，伤口收拢；代价是把这一生的痕迹都忘了。</summary>
    internal sealed class CycleBodySystem : AbilitySystem
    {
        internal CycleBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            // 只剩一口气时才真正触发重塑（血量分支，非 Stage）
            bool dying = missing >= 0.7f;
            float heal = pCtx.Caster.getMaxHealth() * (0.18f + missing * 0.30f + pCtx.Stage * 0.03f);
            if (dying) heal *= 1.45f;

            AbilityKit.SelfHeal(pCtx.Caster, heal);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage * 0.5f, 1f);

            if (dying)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            }
            else
            {
                // 只是小伤小痛，重塑一次便忘了几招
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage * 0.5f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.015f);
        }
    }
}
