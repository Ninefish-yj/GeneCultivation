// ============================================================
// 文件: sprite_058.cs
// 职责: 058 鲸息：一口气沉入体内，护体厚重如深水，离水则窒息。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>058 鲸息：一口气沉入体内，护体厚重如深水，离水则窒息。</summary>
    internal sealed class S058System : AbilitySystem
    {
        internal S058System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f); // 护体如深水
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f),
                    "slowness", 3f); // 深水重压，周围动作迟滞
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 离水太久便窒息
        }
    }
}
