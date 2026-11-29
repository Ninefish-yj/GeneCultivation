// ============================================================
// 文件: sprite_293.cs
// 职责: 293 死神之触：一触断魂，代价是自身生命随每次接触流逝。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>293 死神之触：一触断魂，代价是自身生命随每次接触流逝。</summary>
    internal sealed class S293System : AbilitySystem
    {
        internal S293System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            bool nearDeath = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.3f;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (nearDeath ? 0.55f : 0.18f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (nearDeath) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage); // 生命流逝
        }
    }
}
