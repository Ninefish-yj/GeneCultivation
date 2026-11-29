// ============================================================
// 文件: sprite_160.cs
// 职责: 160 集体潜意识的低语：借用区域众人的念头与技巧，低语同时搅乱敌心；三段众声扰心。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>160 集体潜意识的低语：借用区域众人的念头与技巧，低语同时搅乱敌心；三段众声扰心。</summary>
    internal sealed class S160System : AbilitySystem
    {
        internal S160System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 低语铺开成域
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 群智汇流
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 杂念灌入，敌人迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自我思绪被淹没
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f); // 低语持续供给
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
        }
    }
}
