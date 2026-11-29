// ============================================================
// 文件: sprite_135.cs
// 职责: 135 定身：意志按住目标，自身也被反困，三段反困更久。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>135 定身：意志按住目标，自身也被反困，三段反困更久。</summary>
    internal sealed class ImmobilizeSystem : AbilitySystem
    {
        internal ImmobilizeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "frozen", 3f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "stunned", 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }
}
