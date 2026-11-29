// ============================================================
// 文件: sprite_090.cs
// 职责: 090 换心：把心脏与致命伤对换，按缺失气血回天，二段趁空窗脱身，三段情感遗失。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>090 换心：把心脏与致命伤对换，按缺失气血回天，二段趁空窗脱身，三段情感遗失。</summary>
    internal sealed class S090System : AbilitySystem
    {
        internal S090System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.22f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f); // 换心后的短暂空窗
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每换一次心，便少一段情感
        }
    }
}
