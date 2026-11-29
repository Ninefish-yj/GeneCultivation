// ============================================================
// 文件: sprite_114.cs
// 职责: 114 无声步：抹去脚步与气息，来去无踪；三段时连存在感一并抹去。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>114 无声步：抹去脚步与气息，来去无踪；三段时连存在感一并抹去。</summary>
    internal sealed class S114System : AbilitySystem
    {
        internal S114System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 脚步声被抹去，旁人反而迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 存在感全失，难被人记住
        }
    }
}
