// ============================================================
// 文件: sprite_286.cs
// 职责: 286 灵魂收割：像割麦一样横扫濒死者，收割越多回复越多。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>286 灵魂收割：像割麦一样横扫濒死者，收割越多回复越多。</summary>
    internal sealed class S286System : AbilitySystem
    {
        internal S286System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f);
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.35f)
                damage *= 2f; // 对濒死者加倍
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 死神镰刀的标记
        }
    }
}
