// ============================================================
// 文件: sprite_082.cs
// 职责: 082 铁血：血稠速凝，按缺失气血封口，二段血雾裹住同伴，三段循环渐滞。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>082 铁血：血稠速凝，按缺失气血封口，二段血雾裹住同伴，三段循环渐滞。</summary>
    internal sealed class S082System : AbilitySystem
    {
        internal S082System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.15f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 血雾凝住周围创口
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 血液日益浓稠，循环渐滞
        }
    }
}
