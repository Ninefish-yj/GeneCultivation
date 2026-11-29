// ============================================================
// 文件: sprite_201.cs
// 职责: 201 回息：倒回几息，三段回息后身体僵冷。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>201 回息：倒回几息，三段回息后身体僵冷。</summary>
    internal sealed class BreathReturnSystem : AbilitySystem
    {
        internal BreathReturnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
