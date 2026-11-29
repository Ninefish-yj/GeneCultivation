// ============================================================
// 文件: sprite_049.cs
// 职责: 049 变色：皮色随环境消隐，代价是自我认知一并淡去。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>049 变色：皮色随环境消隐，代价是自我认知一并淡去。</summary>
    internal sealed class S049System : AbilitySystem
    {
        internal S049System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage); // 融入背景
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 形随景易，体表硬化
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 渐忘己形，认知消融
        }
    }
}
