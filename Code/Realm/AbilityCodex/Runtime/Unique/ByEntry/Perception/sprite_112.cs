// ============================================================
// 文件: sprite_112.cs
// 职责: 112 破绽：看穿护甲与招式之隙，削弱后一击命中要害。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>112 破绽：看穿护甲与招式之隙，削弱后一击命中要害。</summary>
    internal sealed class S112System : AbilitySystem
    {
        internal S112System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 看破要害，出手更狠
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 看谁都觉脆弱，气势反而虚了
        }
    }
}
