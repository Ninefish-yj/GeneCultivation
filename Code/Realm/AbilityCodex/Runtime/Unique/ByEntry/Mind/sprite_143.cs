// ============================================================
// 文件: sprite_143.cs
// 职责: 143 恐惧：心底最深的恐惧化为幻象，目标崩溃后退；对重伤者恐惧更深。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>143 恐惧：心底最深的恐惧化为幻象，目标崩溃后退；对重伤者恐惧更深。</summary>
    internal sealed class S143System : AbilitySystem
    {
        internal S143System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            float dread = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.45f ? 1.35f : 1f;
            AbilityKit.Mark(pCtx, pCtx.Target); // 恐惧先刻进心底
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (5f + pCtx.Stage) * dread); // 恐惧令战力溃散
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 幻象直击心神
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f); // 幻象化为现实
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也直面内心最深的恐惧
        }
    }
}
