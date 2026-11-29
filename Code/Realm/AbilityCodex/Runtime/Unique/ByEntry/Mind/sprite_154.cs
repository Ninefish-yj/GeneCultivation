// ============================================================
// 文件: sprite_154.cs
// 职责: 154 群体暗示：对一片区域植入同一条指令，领域内反复重申；三段自身沦为群体意志的一部分。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>154 群体暗示：对一片区域植入同一条指令，领域内反复重申；三段自身沦为群体意志的一部分。</summary>
    internal sealed class S154System : AbilitySystem
    {
        internal S154System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 同一道指令铺满区域
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f); // 众人齐齐听命
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 指令叠写，人心涣散
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己也听命于群体
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f); // 指令反复重申
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.1f);
        }
    }
}
