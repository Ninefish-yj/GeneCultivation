// ============================================================
// 文件: sprite_272.cs
// 职责: 272 枯骨：骨骼由外向内变脆，越碰越碎。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>272 枯骨：骨骼由外向内变脆，越碰越碎。</summary>
    internal sealed class S272System : AbilitySystem
    {
        internal S272System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2) // 一触即碎：已脆弱者额外受伤
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自身骨骼钙化
        }
    }
}
