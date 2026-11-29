// ============================================================
// 文件: sprite_377.cs
// 职责: 377 留白：省略本该发生的环节，空白处反而生出转机。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>377 留白：省略本该发生的环节，空白处反而生出转机。</summary>
    internal sealed class S377System : AbilitySystem
    {
        internal S377System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 环节被省略
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 记忆缺失
        }
    }
}
