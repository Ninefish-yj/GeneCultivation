// ============================================================
// 文件: sprite_361.cs
// 职责: 361 自动修复：机械体自我修复，材料耗尽前几乎打不死。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>361 自动修复：机械体自我修复，材料耗尽前几乎打不死。</summary>
    internal sealed class S361System : AbilitySystem
    {
        internal S361System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.12f) * (0.8f + pCtx.Stage * 0.15f);
            AbilityKit.SelfHeal(pCtx.Caster, amount);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 修复材料将尽
        }
    }
}
