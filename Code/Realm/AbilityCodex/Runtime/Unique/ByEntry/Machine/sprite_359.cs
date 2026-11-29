// ============================================================
// 文件: sprite_359.cs
// 职责: 359 磁极反转：让目标身上的磁性反过来，吸变斥、斥变吸。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>359 磁极反转：让目标身上的磁性反过来，吸变斥、斥变吸。</summary>
    internal sealed class S359System : AbilitySystem
    {
        internal S359System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自身方向感尽失
        }
    }
}
