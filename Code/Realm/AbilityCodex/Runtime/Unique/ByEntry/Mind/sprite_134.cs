// ============================================================
// 文件: sprite_134.cs
// 职责: 134 分神：杂念迟滞目标，三段自身也被杂念拖住。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>134 分神：杂念迟滞目标，三段自身也被杂念拖住。</summary>
    internal sealed class DistractionSystem : AbilitySystem
    {
        internal DistractionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 2.5f + pCtx.Stage * 0.5f, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 2.5f, "stunned", 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
