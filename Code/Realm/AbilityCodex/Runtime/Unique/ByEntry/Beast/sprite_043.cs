// ============================================================
// 文件: sprite_043.cs
// 职责: 043 狐惑：眼波一转，意志薄弱者当场忘了该往哪走。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>043 狐惑：眼波一转，意志薄弱者当场忘了该往哪走。</summary>
    internal sealed class S043System : AbilitySystem
    {
        internal S043System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.7f); // 迷失方向
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 意志坚定者亦动摇
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 自己困在自造的魅惑里，难辨真假
        }
    }
}
