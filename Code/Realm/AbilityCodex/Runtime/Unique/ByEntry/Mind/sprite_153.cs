// ============================================================
// 文件: sprite_153.cs
// 职责: 153 意志锁：封死目标施展超能的意志，反锁之力同时落在施法者身上。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>153 意志锁：封死目标施展超能的意志，反锁之力同时落在施法者身上。</summary>
    internal sealed class S153System : AbilitySystem
    {
        internal S153System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage); // 锁先扣在自己手上
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4f + pCtx.Stage * 1.5f); // 施术意志被封死
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 能力尽封，底气全失
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 能力时灵时不灵
        }
    }
}
