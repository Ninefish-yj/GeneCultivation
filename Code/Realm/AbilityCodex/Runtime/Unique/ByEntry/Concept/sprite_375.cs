// ============================================================
// 文件: sprite_375.cs
// 职责: 375 临界点：触及事物的临界点，微小变化引发巨大后果。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>375 临界点：触及事物的临界点，微小变化引发巨大后果。</summary>
    internal sealed class S375System : AbilitySystem
    {
        internal S375System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "weakened", 2f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.25f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自身站在临界
        }
    }
}
