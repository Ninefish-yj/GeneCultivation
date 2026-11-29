// ============================================================
// 文件: sprite_012.cs
// 职责: 012 流沙：地面暂时失去支撑力，像流体般吞噬陷入者，越挣越沉。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>012 流沙：地面暂时失去支撑力，像流体般吞噬陷入者，越挣越沉。</summary>
    internal sealed class S012System : AbilitySystem
    {
        internal S012System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 陷得越深力气流失越快
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 脚下再无实地
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 越挣越沉
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 1.2f); // 沙海没顶
        }
    }
}
