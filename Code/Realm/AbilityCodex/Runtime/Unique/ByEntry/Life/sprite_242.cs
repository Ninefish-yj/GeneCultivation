// ============================================================
// 文件: sprite_242.cs
// 职责: 242 脉搏共振：强行同频削弱目标行动，施法者借律动闪身；三段自己心律被带乱。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>242 脉搏共振：强行同频削弱目标行动，施法者借律动闪身；三段自己心律被带乱。</summary>
    internal sealed class S242System : AbilitySystem
    {
        internal S242System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.1f), 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.6f); // 心跳同步带来的预判
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 二段：心跳被带乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 自己的心律也不齐
        }
    }
}
