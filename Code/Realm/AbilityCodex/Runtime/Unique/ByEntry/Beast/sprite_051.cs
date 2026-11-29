// ============================================================
// 文件: sprite_051.cs
// 职责: 051 猿臂：手臂伸长攫取远处目标，再一把拽回身前。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>051 猿臂：手臂伸长攫取远处目标，再一把拽回身前。</summary>
    internal sealed class S051System : AbilitySystem
    {
        internal S051System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool caught = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            if (!caught)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先够到，再收手
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.17f + pCtx.Stage * 0.03f)); // 拽回时的撞击
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 被缠住拖慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 双臂过长，日常反成累赘
        }
    }
}
