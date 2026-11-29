// ============================================================
// 文件: sprite_344.cs
// 职责: 344 合金骨：骨骼换成合金，坚不可摧却压得行动艰难。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>344 合金骨：骨骼换成合金，坚不可摧却压得行动艰难。</summary>
    internal sealed class S344System : AbilitySystem
    {
        internal S344System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }
}
