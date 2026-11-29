// ============================================================
// 文件: sprite_024.cs
// 职责: 024 风刃：把气流压成薄刃斩出，越锋利需要的空气越洁净。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>024 风刃：把气流压成薄刃斩出，越锋利需要的空气越洁净。</summary>
    internal sealed class S024System : AbilitySystem
    {
        internal S024System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float blade = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "stunned", 1.2f + pCtx.Stage * 0.4f); // 刃过而人未觉
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "slowness", 2.5f); // 刃后稀薄真空
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 空气被抽干，几近窒息
        }
    }
}
