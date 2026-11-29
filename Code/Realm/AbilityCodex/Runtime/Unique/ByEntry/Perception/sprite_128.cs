// ============================================================
// 文件: sprite_128.cs
// 职责: 128 命轨视：看见行动轨迹，提前站上必经之路；自身也被轨迹束缚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>128 命轨视：看见行动轨迹，提前站上必经之路；自身也被轨迹束缚。</summary>
    internal sealed class S128System : AbilitySystem
    {
        internal S128System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 站上必经之路，出手更准
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 来路去路皆明
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自身也被命运之轨束缚，难脱
        }
    }
}
