// ============================================================
// 文件: sprite_005.cs
// 职责: 005 静水镜：水面静如镜，镜中映出的不是现在而是此地的过去。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>005 静水镜：水面静如镜，镜中映出的不是现在而是此地的过去。</summary>
    internal sealed class S005System : AbilitySystem
    {
        internal S005System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target); // 镜面记下这一刻，留待回溯
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 映出旧影，稳住心神
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f), "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 今生与前世难辨
            }
        }
    }
}
