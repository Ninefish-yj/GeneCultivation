// ============================================================
// 文件: sprite_064.cs
// 职责: 064 虎跃合击：与影合一扑向要害，残血之敌一击制敌。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>064 虎跃合击：与影合一扑向要害，残血之敌一击制敌。</summary>
    internal sealed class S064System : AbilitySystem
    {
        internal S064System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.45f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.24f + pCtx.Stage * 0.08f)); // 直取要害
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.1f);
                AbilityKit.Mark(pCtx, pCtx.Target); // 真假难辨，留印待下一扑
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f); // 兽势压身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自我被兽性淹没，渐失人形
        }
    }
}
