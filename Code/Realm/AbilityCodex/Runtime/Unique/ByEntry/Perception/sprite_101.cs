// ============================================================
// 文件: sprite_101.cs
// 职责: 101 听微：放大听觉捕捉心跳，声息入耳即令对方失神，三段时众声反灌自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>101 听微：放大听觉捕捉心跳，声息入耳即令对方失神，三段时众声反灌自身。</summary>
    internal sealed class S101System : AbilitySystem
    {
        internal S101System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 心跳就是坐标
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); // 听见杀意先动
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 众声嘈杂，日夜不宁
        }
    }
}
