// ============================================================
// 文件: sprite_062.cs
// 职责: 062 公牛怒：伤得越重怒意越盛，怒极时敌我难辨。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>062 公牛怒：伤得越重怒意越盛，怒极时敌我难辨。</summary>
    internal sealed class S062System : AbilitySystem
    {
        internal S062System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + missing * 5f + pCtx.Stage); // 痛感退去只剩凶性
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.12f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 冲势压人
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 怒极失控
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 不辨敌我
            }
        }
    }
}
