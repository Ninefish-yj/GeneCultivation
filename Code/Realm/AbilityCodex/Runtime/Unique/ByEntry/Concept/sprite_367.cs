// ============================================================
// 文件: sprite_367.cs
// 职责: 367 空白：抹去一个概念，目标一时无法理解眼前之物。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>367 空白：抹去一个概念，目标一时无法理解眼前之物。</summary>
    internal sealed class S367System : AbilitySystem
    {
        internal S367System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 自身认知也出现空白
        }
    }
}
