// ============================================================
// 文件: sprite_385.cs
// 职责: 385 剥夺：夺走目标的一项能力概念，剥夺越久反剥夺越近。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>385 剥夺：夺走目标的一项能力概念，剥夺越久反剥夺越近。</summary>
    internal sealed class S385System : AbilitySystem
    {
        internal S385System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 能力随时被反剥夺
        }
    }
}
