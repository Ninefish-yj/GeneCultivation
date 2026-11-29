// ============================================================
// 文件: sprite_368.cs
// 职责: 368 悖论：制造逻辑死循环，困得越深自身的矛盾也越重。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>368 悖论：制造逻辑死循环，困得越深自身的矛盾也越重。</summary>
    internal sealed class S368System : AbilitySystem
    {
        internal S368System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.8f); // 存在动摇
        }
    }
}
