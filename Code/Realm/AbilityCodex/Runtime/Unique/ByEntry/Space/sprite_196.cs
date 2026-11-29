// ============================================================
// 文件: sprite_196.cs
// 职责: 196 界门：被动步履轻快；两处之间打开稳定通道，可反复穿行，友军借门疗息。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>196 界门：被动步履轻快；两处之间打开稳定通道，可反复穿行，友军借门疗息。</summary>
    internal sealed class S196System : AbilitySystem
    {
        internal S196System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 7f + pCtx.Stage, 1f); // 常开的界门
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 门内气息温养
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 门后世界难测，心神不安
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
