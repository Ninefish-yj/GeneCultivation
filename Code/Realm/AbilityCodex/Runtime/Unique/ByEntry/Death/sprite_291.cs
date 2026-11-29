// ============================================================
// 文件: sprite_291.cs
// 职责: 291 万物凋敝：区域内一切加速衰亡，连施法者的生机也在流失。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>291 万物凋敝：区域内一切加速衰亡，连施法者的生机也在流失。</summary>
    internal sealed class S291System : AbilitySystem
    {
        internal S291System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
