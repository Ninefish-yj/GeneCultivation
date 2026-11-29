// ============================================================
// 文件: sprite_376.cs
// 职责: 376 归谬：把敌人的前提推到荒谬极端，令其信念崩塌。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>376 归谬：把敌人的前提推到荒谬极端，令其信念崩塌。</summary>
    internal sealed class S376System : AbilitySystem
    {
        internal S376System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 自己也钻牛角尖
        }
    }
}
