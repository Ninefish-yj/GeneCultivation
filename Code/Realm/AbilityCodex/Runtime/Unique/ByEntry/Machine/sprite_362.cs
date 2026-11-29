// ============================================================
// 文件: sprite_362.cs
// 职责: 362 逻辑锁：用悖论锁死机械或心智，锁得越深自己也越难思考。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>362 逻辑锁：用悖论锁死机械或心智，锁得越深自己也越难思考。</summary>
    internal sealed class S362System : AbilitySystem
    {
        internal S362System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 思维卡死
        }
    }
}
