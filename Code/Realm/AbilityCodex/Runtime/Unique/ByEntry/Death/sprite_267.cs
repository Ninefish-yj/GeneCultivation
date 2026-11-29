// ============================================================
// 文件: sprite_267.cs
// 职责: 267 腐化：腐毒附着，再命中则扩散；三段自身染毒。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>267 腐化：腐毒附着，再命中则扩散；三段自身染毒。</summary>
    internal sealed class CorruptionSystem : AbilitySystem
    {
        internal CorruptionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "poisoned", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.4f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }
}
