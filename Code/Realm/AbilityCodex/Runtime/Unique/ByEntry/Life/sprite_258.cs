// ============================================================
// 文件: sprite_258.cs
// 职责: 258 血肉重生：濒死时以血肉重塑身躯，缺口越大恢复越猛；三段血肉日渐枯槁。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>258 血肉重生：濒死时以血肉重塑身躯，缺口越大恢复越猛；三段血肉日渐枯槁。</summary>
    internal sealed class S258System : AbilitySystem
    {
        internal S258System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.45f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 二段：脱胎换骨，皮肉更厚
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f); // 万死不灭的余勇
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每次重塑都耗去大量血肉
            }
        }
    }
}
