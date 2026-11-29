// ============================================================
// 文件: sprite_007.cs
// 职责: 007 磁极：操控铁磁之物朝一个点汇聚，自身同步带上同极磁性。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>007 磁极：操控铁磁之物朝一个点汇聚，自身同步带上同极磁性。</summary>
    internal sealed class S007System : AbilitySystem
    {
        internal S007System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float tight = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.05f)); // 铁流朝宗
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "stunned", 1.4f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 目标被磁化
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight * 1.4f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身磁性紊乱，铁质流失
        }
    }
}
