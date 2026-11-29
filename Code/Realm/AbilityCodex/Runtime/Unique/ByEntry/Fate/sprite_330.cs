// ============================================================
// 文件: sprite_330.cs
// 职责: 330 命运主宰：在领域内随意安排结局，主宰越久反噬越重。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>330 命运主宰：在领域内随意安排结局，主宰越久反噬越重。</summary>
    internal sealed class S330System : AbilitySystem
    {
        internal S330System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.45f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 难逃主宰之责
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
        }
    }
}
