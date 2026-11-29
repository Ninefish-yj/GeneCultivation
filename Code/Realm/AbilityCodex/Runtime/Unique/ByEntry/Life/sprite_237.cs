// ============================================================
// 文件: sprite_237.cs
// 职责: 237 回春：先补齐自身亏空，再把余力散给周围；三段停在青春，不再随岁月流转。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>237 回春：先补齐自身亏空，再把余力散给周围；三段停在青春，不再随岁月流转。</summary>
    internal sealed class S237System : AbilitySystem
    {
        internal S237System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.22f));
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage); // 二段：枯骨生肉，生机亢奋
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 永停青春，动作不再利落
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 难历沧桑，身心一同停滞
            }
        }
    }
}
