// ============================================================
// 文件: sprite_061.cs
// 职责: 061 枭首：脚步彻底无声，贴背而行，标记之后一刀抹喉。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>061 枭首：脚步彻底无声，贴背而行，标记之后一刀抹喉。</summary>
    internal sealed class S061System : AbilitySystem
    {
        internal S061System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先贴近、再落印
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 存在感被抹薄
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.06f)); // 匕首抵喉方觉
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 白日里他也如影，存在感尽失
        }
    }
}
