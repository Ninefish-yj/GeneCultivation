// ============================================================
// 文件: sprite_098.cs
// 职责: 098 轮回身：濒死之际重塑回壮年巅峰，越接近死亡回得越多，三段前尘尽忘。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>098 轮回身：濒死之际重塑回壮年巅峰，越接近死亡回得越多，三段前尘尽忘。</summary>
    internal sealed class S098System : AbilitySystem
    {
        internal S098System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float heal = pCtx.Caster.getMaxHealth() * (0.18f + missing * 0.30f + pCtx.Stage * 0.03f);
            if (pCtx.Stage >= 2 && missing > 0.5f) heal *= 1.3f; // 濒死时重塑更彻底
            AbilityKit.SelfHeal(pCtx.Caster, heal);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 新躯未稳，借势脱身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 记忆与积累一并遗忘
        }
    }
}
