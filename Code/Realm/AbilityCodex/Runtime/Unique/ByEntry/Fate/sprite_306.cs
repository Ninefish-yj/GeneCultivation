// ============================================================
// 文件: sprite_306.cs
// 职责: 306 代价转移：把代价推给别处，推得越远积得越重。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>306 代价转移：把代价推给别处，推得越远积得越重。</summary>
    internal sealed class S306System : AbilitySystem
    {
        internal S306System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 承接的代价越积越重
        }
    }
}
