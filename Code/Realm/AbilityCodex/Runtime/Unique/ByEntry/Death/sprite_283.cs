// ============================================================
// 文件: sprite_283.cs
// 职责: 283 死亡标记：先落印，再在印上收命。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>283 死亡标记：先落印，再在印上收命。</summary>
    internal sealed class S283System : AbilitySystem
    {
        internal S283System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 印记反噬
        }
    }
}
