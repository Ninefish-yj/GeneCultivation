// ============================================================
// 文件: sprite_207.cs
// 职责: 207 前瞻：先立下预判，预言应验时抢先出手，未来却反过来束住自己。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>207 前瞻：先立下预判，预言应验时抢先出手，未来却反过来束住自己。</summary>
    internal sealed class S207System : AbilitySystem
    {
        internal S207System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool foreseen = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!foreseen)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 标出数息后的自己
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage); // 提前让开
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 对手仍停在原处
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f)); // 应验一击
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            }
            if (pCtx.Stage >= 2 && foreseen)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 预见越远，越能掐住对方气力
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 被未来束缚，失去当下
        }
    }
}
