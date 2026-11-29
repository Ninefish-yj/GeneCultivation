// ============================================================
// 文件: sprite_074.cs
// 职责: 074 铁胃：吞下腐蚀之物反而汲取养分，按缺失气血回补，三段营养透支。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>074 铁胃：吞下腐蚀之物反而汲取养分，按缺失气血回补，三段营养透支。</summary>
    internal sealed class S074System : AbilitySystem
    {
        internal S074System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.10f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 胃壁将吞下的杂质炼成护膜
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "poisoned", 2f + pCtx.Stage); // 反刍的腐蚀物外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 营养透支，愈后极度虚弱
        }
    }
}
