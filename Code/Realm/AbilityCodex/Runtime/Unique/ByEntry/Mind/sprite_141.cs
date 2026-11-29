// ============================================================
// 文件: sprite_141.cs
// 职责: 141 失忆：抹去最近一段记忆，目标忘了要做什么；三段施法者自己的记忆也斑驳。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>141 失忆：抹去最近一段记忆，目标忘了要做什么；三段施法者自己的记忆也斑驳。</summary>
    internal sealed class S141System : AbilitySystem
    {
        internal S141System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f); // 翻找记忆时自己也短暂失神
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.6f); // 忘了自己要做什么
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 动作接不上前一段
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 往事成空，斗志塌陷
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的记忆也随之斑驳
        }
    }
}
