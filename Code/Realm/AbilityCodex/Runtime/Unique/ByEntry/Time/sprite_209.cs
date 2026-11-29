// ============================================================
// 文件: sprite_209.cs
// 职责: 209 回光：越接近倒下，定格越久，把残躯钉在倒下前一刻。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>209 回光：越接近倒下，定格越久，把残躯钉在倒下前一刻。</summary>
    internal sealed class S209System : AbilitySystem
    {
        internal S209System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Clamp(3.5f + missing * 4f + pCtx.Stage * 0.6f, 3.5f, 9f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f); // 周身在定格余波里
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 困在那一刻，难以前进
        }
    }
}
