// ============================================================
// 文件: sprite_235.cs
// 职责: 235 共生：与他人共享恢复；自身缺口越大分出去的生机越多，三段把性命绑在一起。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>235 共生：与他人共享恢复；自身缺口越大分出去的生机越多，三段把性命绑在一起。</summary>
    internal sealed class S235System : AbilitySystem
    {
        internal S235System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.16f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.07f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 二段：链接成形，护住双方
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 三段：与万物同命，再分一次生机
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 命绑在一起，一损俱损
            }
        }
    }
}
