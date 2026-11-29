// ============================================================
// 文件: sprite_077.cs
// 职责: 077 血怒：伤越重怒越盛，狂暴时长按缺失气血延伸，二段怒意外溢，三段战后伤发。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>077 血怒：伤越重怒越盛，狂暴时长按缺失气血延伸，二段怒意外溢，三段战后伤发。</summary>
    internal sealed class S077System : AbilitySystem
    {
        internal S077System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3f + missing * 4f + pCtx.Stage * 0.5f, 3f, 9f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 痛觉钝化，旧伤战后一并爆发
        }
    }
}
