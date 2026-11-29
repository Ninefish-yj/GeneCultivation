// ============================================================
// 文件: sprite_236.cs
// 职责: 236 净化：以光洗去污秽；净化越广越费神，三段自身容不得半点瑕疵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>236 净化：以光洗去污秽；净化越广越费神，三段自身容不得半点瑕疵。</summary>
    internal sealed class S236System : AbilitySystem
    {
        internal S236System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.2f, 1.6f, 8.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.12f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：净化再波及外一圈
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 一切污浊不侵
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 过于纯粹，反被洁净反噬
            }
        }
    }
}
