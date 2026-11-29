// ============================================================
// 文件: sprite_234.cs
// 职责: 234 止血：按缺失生命凝血，三段凝血后行动迟缓。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>234 止血：按缺失生命凝血，三段凝血后行动迟缓。</summary>
    internal sealed class StaunchSystem : AbilitySystem
    {
        internal StaunchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.2f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }
}
