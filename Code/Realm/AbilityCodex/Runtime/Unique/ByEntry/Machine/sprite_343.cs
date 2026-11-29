// ============================================================
// 文件: sprite_343.cs
// 职责: 343 齿轮心：机械心脏提供稳定动力，也带走人性的温度。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>343 齿轮心：机械心脏提供稳定动力，也带走人性的温度。</summary>
    internal sealed class S343System : AbilitySystem
    {
        internal S343System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 失去人性温度
        }
    }
}
