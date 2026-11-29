// ============================================================
// 文件: sprite_070.cs
// 职责: 070 自愈：伤口收口并护体，三段自愈耗尽气力。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>070 自愈：伤口收口并护体，三段自愈耗尽气力。</summary>
    internal sealed class SelfMendSystem : AbilitySystem
    {
        internal SelfMendSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
