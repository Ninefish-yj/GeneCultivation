// ============================================================
// 文件: sprite_028.cs
// 职责: 028 焚风：引出一股高温干风，风过之处水分被抽干、万物焦枯。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>028 焚风：引出一股高温干风，风过之处水分被抽干、万物焦枯。</summary>
    internal sealed class S028System : AbilitySystem
    {
        internal S028System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 水分被抽干，行动滞涩
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.3f, 1.2f, 9f), "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身水分被蒸干，形同枯槁
        }
    }
}
