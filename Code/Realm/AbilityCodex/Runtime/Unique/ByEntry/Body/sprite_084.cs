// ============================================================
// 文件: sprite_084.cs
// 职责: 084 影缚：自己的影子缠住敌人的影子，长时拖慢，二段定身，三段自己也难脱影。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>084 影缚：自己的影子缠住敌人的影子，长时拖慢，二段定身，三段自己也难脱影。</summary>
    internal sealed class S084System : AbilitySystem
    {
        internal S084System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 影与影先系在一起
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f); // 影被钉住，人也不能动
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 他同样脱不开自己的影子
        }
    }
}
