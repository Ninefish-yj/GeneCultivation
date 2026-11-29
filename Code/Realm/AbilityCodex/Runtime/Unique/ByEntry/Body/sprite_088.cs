// ============================================================
// 文件: sprite_088.cs
// 职责: 088 铜筋铁骨：筋骨全面强化，护体与狂暴并行，二段气血充盈，三段沉重失捷。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>088 铜筋铁骨：筋骨全面强化，护体与狂暴并行，二段气血充盈，三段沉重失捷。</summary>
    internal sealed class S088System : AbilitySystem
    {
        internal S088System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 身形沉重，敏捷尽失
        }
    }
}
