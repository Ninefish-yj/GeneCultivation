// ============================================================
// 文件: sprite_094.cs
// 职责: 094 撑天柱：身躯无限伸长撑起一方，领域内持续加固护体并压住来敌，三段难以收回。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>094 撑天柱：身躯无限伸长撑起一方，领域内持续加固护体并压住来敌，三段难以收回。</summary>
    internal sealed class S094System : AbilitySystem
    {
        internal S094System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 拉伸过度，再难收回原形
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f); // 撑住的每一刻都在加固护体
        }
    }
}
