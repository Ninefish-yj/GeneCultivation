// ============================================================
// 文件: sprite_319.cs
// 职责: 319 替死符：以符代死，三段符纸烧尽反噬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>319 替死符：以符代死，三段符纸烧尽反噬。</summary>
    internal sealed class DeathWardSystem : AbilitySystem
    {
        internal DeathWardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * Mathf.Max(0.12f, missing * 0.45f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
    }
}
