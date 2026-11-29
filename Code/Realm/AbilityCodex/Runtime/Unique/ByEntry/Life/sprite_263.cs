// ============================================================
// 文件: sprite_263.cs
// 职责: 263 永生：把生命锚定于不老，厚盾厚回复；三段永失变化，如化石般静止。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>263 永生：把生命锚定于不老，厚盾厚回复；三段永失变化，如化石般静止。</summary>
    internal sealed class S263System : AbilitySystem
    {
        internal S263System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f + pCtx.Stage * 1.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage); // 二段：寿元无限，行踪难测
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 8f); // 永失变化，如化石般静止
        }
    }
}
