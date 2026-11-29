// ============================================================
// 文件: sprite_054.cs
// 职责: 054 蚕茧：吐丝裹身硬抗刀剑，茧内缓缓回血却动弹不得。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>054 蚕茧：吐丝裹身硬抗刀剑，茧内缓缓回血却动弹不得。</summary>
    internal sealed class S054System : AbilitySystem
    {
        internal S054System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f); // 金茧固若金汤
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f));
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.2f); // 茧居领域
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 3f); // 破茧前需长眠，全无防备
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f); // 茧内持续修复
        }
    }
}
