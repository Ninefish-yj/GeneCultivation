// ============================================================
// 文件: sprite_243.cs
// 职责: 243 抗菌：封闭创口加厚护盾，再把免疫分给周围；三段失去免疫弹性。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>243 抗菌：封闭创口加厚护盾，再把免疫分给周围；三段失去免疫弹性。</summary>
    internal sealed class S243System : AbilitySystem
    {
        internal S243System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 二段：免疫外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 失去弹性，对新病格外脆弱
        }
    }
}
