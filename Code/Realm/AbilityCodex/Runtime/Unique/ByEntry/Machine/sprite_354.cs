// ============================================================
// 文件: sprite_354.cs
// 职责: 354 磁力飞行：借磁力凌空，飞得越高越难控制落点。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>354 磁力飞行：借磁力凌空，飞得越高越难控制落点。</summary>
    internal sealed class S354System : AbilitySystem
    {
        internal S354System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), 2f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 被磁力吸引撞伤
        }
    }
}
