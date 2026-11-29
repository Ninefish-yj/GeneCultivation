// ============================================================
// 文件: sprite_240.cs
// 职责: 240 愈合之光：温暖光域持续疗伤；三段照亮别人时也在烧自己的生机。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>240 愈合之光：温暖光域持续疗伤；三段照亮别人时也在烧自己的生机。</summary>
    internal sealed class S240System : AbilitySystem
    {
        internal S240System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 0.8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 二段：光也照到自己
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 普照万物，自身被光耗空
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }
}
