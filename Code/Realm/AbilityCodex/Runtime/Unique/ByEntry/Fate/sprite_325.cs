// ============================================================
// 文件: sprite_325.cs
// 职责: 325 孤注：押上一切换一次终结一击，筹码越大越难回头。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>325 孤注：押上一切换一次终结一击，筹码越大越难回头。</summary>
    internal sealed class S325System : AbilitySystem
    {
        internal S325System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + missing * 0.5f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f + pCtx.Stage); // 押上的一切
        }
    }
}
