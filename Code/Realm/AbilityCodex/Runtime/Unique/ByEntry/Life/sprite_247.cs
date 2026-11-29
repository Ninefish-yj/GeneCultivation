// ============================================================
// 文件: sprite_247.cs
// 职责: 247 回魂草：吊命灵草按缺失生命补足，命悬一线时最猛；三段每次还魂都烧寿元。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>247 回魂草：吊命灵草按缺失生命补足，命悬一线时最猛；三段每次还魂都烧寿元。</summary>
    internal sealed class S247System : AbilitySystem
    {
        internal S247System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.4f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f
                        + pCtx.Caster.getMaxHealth() * 0.02f); // 二段：药气外散
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每转还魂都以自身生命为引
        }
    }
}
