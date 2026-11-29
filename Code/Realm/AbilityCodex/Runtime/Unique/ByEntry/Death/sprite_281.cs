// ============================================================
// 文件: sprite_281.cs
// 职责: 281 还魂：让刚死之人短暂清醒，替自己挡下一劫。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>281 还魂：让刚死之人短暂清醒，替自己挡下一劫。</summary>
    internal sealed class S281System : AbilitySystem
    {
        internal S281System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 借躯重生，半死不活
        }
    }
}
