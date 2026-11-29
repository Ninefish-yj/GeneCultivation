// ============================================================
// 文件: sprite_305.cs
// 职责: 305 庇护：替目标挡下一次灾厄，灾厄最终回到自己身上。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>305 庇护：替目标挡下一次灾厄，灾厄最终回到自己身上。</summary>
    internal sealed class S305System : AbilitySystem
    {
        internal S305System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 替人挡灾，灾厄缠身
        }
    }
}
