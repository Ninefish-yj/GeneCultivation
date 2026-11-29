// ============================================================
// 文件: sprite_393.cs
// 职责: 393 无：让事物回归"无"，施法者也随之趋向虚无。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>393 无：让事物回归"无"，施法者也随之趋向虚无。</summary>
    internal sealed class S393System : AbilitySystem
    {
        internal S393System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); // 存在感稀薄
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身趋向虚无
        }
    }
}
