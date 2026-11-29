// ============================================================
// 文件: sprite_102.cs
// 职责: 102 闻香：以气味读情绪，恐惧与谎言拖慢脚步；三段时自身气味也暴露。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>102 闻香：以气味读情绪，恐惧与谎言拖慢脚步；三段时自身气味也暴露。</summary>
    internal sealed class S102System : AbilitySystem
    {
        internal S102System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 恐惧是有气味的，循味锁定
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 浑身是味，无处遁形
        }
    }
}
