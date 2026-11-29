// ============================================================
// 文件: sprite_363.cs
// 职责: 363 高温刃：能量凝成高温之刃，斩击附带持续灼烧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>363 高温刃：能量凝成高温之刃，斩击附带持续灼烧。</summary>
    internal sealed class S363System : AbilitySystem
    {
        internal S363System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3.5f); // 握不住刀柄
        }
    }
}
