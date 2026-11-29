// ============================================================
// 文件: sprite_329.cs
// 职责: 329 命定之死：为目标定下死期，越接近死期伤害越重。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>329 命定之死：为目标定下死期，越接近死期伤害越重。</summary>
    internal sealed class S329System : AbilitySystem
    {
        internal S329System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool doomed = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (doomed ? 0.45f : 0.16f) * pCtx.Stage);
            if (doomed) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 听见大限脚步
        }
    }
}
