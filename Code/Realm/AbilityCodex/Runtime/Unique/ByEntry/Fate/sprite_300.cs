// ============================================================
// 文件: sprite_300.cs
// 职责: 300 预言：先立预言，应验时重创脱身；三段预言反噬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>300 预言：先立预言，应验时重创脱身；三段预言反噬。</summary>
    internal sealed class ProphecySystem : AbilitySystem
    {
        internal ProphecySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); return; }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
