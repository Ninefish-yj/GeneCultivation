// ============================================================
// 文件: sprite_010.cs
// 职责: 010 地脉：唤醒脚下的地脉隆起成墙，站在脉上者得大地庇护。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>010 地脉：唤醒脚下的地脉隆起成墙，站在脉上者得大地庇护。</summary>
    internal sealed class S010System : AbilitySystem
    {
        internal S010System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 与地脉共振过深，如石般僵硬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f); // 站在脉上，大地持续供护
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f); // 沟壑交错困敌
        }
    }
}
