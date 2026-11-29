// ============================================================
// 文件: sprite_018.cs
// 职责: 018 硫焰：点燃带硫的黄焰，灼烧同时令伤口久久不能收口。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>018 硫焰：点燃带硫的黄焰，灼烧同时令伤口久久不能收口。</summary>
    internal sealed class S018System : AbilitySystem
    {
        internal S018System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.4f, 1.2f, 9f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 焦土外扩
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 血肉被自身火毒侵蚀
        }
    }
}
