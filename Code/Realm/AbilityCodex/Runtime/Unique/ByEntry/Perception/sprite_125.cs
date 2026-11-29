// ============================================================
// 文件: sprite_125.cs
// 职责: 125 摄魂瞳：对视即扰动心神，留下魂印；三段时魂也被反摄。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>125 摄魂瞳：对视即扰动心神，留下魂印；三段时魂也被反摄。</summary>
    internal sealed class S125System : AbilitySystem
    {
        internal S125System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 目光留下魂印
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自身魂也被反摄，心神不稳
        }
    }
}
