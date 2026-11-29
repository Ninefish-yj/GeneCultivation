// ============================================================
// 文件: sprite_366.cs
// 职责: 366 折光：扭曲"方向"这一概念，攻击偏转，自己也跌跌撞撞。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>366 折光：扭曲"方向"这一概念，攻击偏转，自己也跌跌撞撞。</summary>
    internal sealed class S366System : AbilitySystem
    {
        internal S366System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 方向感尽失
        }
    }
}
