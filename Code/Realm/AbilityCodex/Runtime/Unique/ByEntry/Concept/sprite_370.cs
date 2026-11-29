// ============================================================
// 文件: sprite_370.cs
// 职责: 370 名讳：唤出真名，名字本身即成枷锁。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>370 名讳：唤出真名，名字本身即成枷锁。</summary>
    internal sealed class S370System : AbilitySystem
    {
        internal S370System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 真名易被人知
        }
    }
}
