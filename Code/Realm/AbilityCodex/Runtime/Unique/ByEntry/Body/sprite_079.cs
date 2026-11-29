// ============================================================
// 文件: sprite_079.cs
// 职责: 079 缩骨：骨骼压缩钻入极窄缝隙，二段缩小受击面，三段缩至极小难以复原。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>079 缩骨：骨骼压缩钻入极窄缝隙，二段缩小受击面，三段缩至极小难以复原。</summary>
    internal sealed class S079System : AbilitySystem
    {
        internal S079System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage); // 体量变小，正面更难被击中
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 缩骨过度，恢复极慢
        }
    }
}
