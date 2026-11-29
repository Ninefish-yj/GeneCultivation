// ============================================================
// 文件: sprite_039.cs
// 职责: 039 蛇蛊：目光落处蛊毒入体，麻痹沿经脉蔓延。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>039 蛇蛊：目光落处蛊毒入体，麻痹沿经脉蔓延。</summary>
    internal sealed class S039System : AbilitySystem
    {
        internal S039System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f + pCtx.Stage); // 蛊毒先入体
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.85f, "stunned", 1f + pCtx.Stage * 0.5f); // 心脉麻痹
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 蛊毒反噬，自身经脉时常麻痹
        }
    }
}
