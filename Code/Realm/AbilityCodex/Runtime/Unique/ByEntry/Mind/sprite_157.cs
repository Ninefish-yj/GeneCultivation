// ============================================================
// 文件: sprite_157.cs
// 职责: 157 夺舍：短暂占据目标身体，原身僵立；三段自身躯体无人照看而衰败。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>157 夺舍：短暂占据目标身体，原身僵立；三段自身躯体无人照看而衰败。</summary>
    internal sealed class S157System : AbilitySystem
    {
        internal S157System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float hold = 3f + pCtx.Stage + (pCtx.Target != null ? (1f - pCtx.Target.getHealthRatio()) * 2f : 0f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 灵魂落印
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", hold); // 占据期间身体僵立
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 借躯养己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自己的身体日渐衰败
        }
    }
}
