// ============================================================
// 文件: sprite_181.cs
// 职责: 181 领域展开：被动步履轻快；展开专属空间，域内我为主，领域收缩时元气反噬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>181 领域展开：被动步履轻快；展开专属空间，域内我为主，领域收缩时元气反噬。</summary>
    internal sealed class S181System : AbilitySystem
    {
        internal S181System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f, true); // 领域展开：存活期内挂领域视觉盘面
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 域内一切被己方节奏拖住
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 域内为王，收缩时元气大伤
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f); // 域内气势持续
        }
    }
}
