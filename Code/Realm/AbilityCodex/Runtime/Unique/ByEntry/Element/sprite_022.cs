// ============================================================
// 文件: sprite_022.cs
// 职责: 022 雾隐：融入一层随呼吸起伏的薄雾，可从雾隙中窥敌。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>022 雾隐：融入一层随呼吸起伏的薄雾，可从雾隙中窥敌。</summary>
    internal sealed class S022System : AbilitySystem
    {
        internal S022System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 8f), "slowness", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 从雾隙里看清敌人
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 形体涣散，难以聚回人形
        }
    }
}
