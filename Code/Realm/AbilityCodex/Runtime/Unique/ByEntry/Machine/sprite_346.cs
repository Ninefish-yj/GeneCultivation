// ============================================================
// 文件: sprite_346.cs
// 职责: 346 发条：给自己上紧发条，持续行动，松劲后加倍疲惫。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>346 发条：给自己上紧发条，持续行动，松劲后加倍疲惫。</summary>
    internal sealed class S346System : AbilitySystem
    {
        internal S346System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 发条松后几近瘫痪
        }
    }
}
