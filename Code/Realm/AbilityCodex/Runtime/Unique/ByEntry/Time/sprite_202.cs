// ============================================================
// 文件: sprite_202.cs
// 职责: 202 迟滞：感觉与动作错位，外圈慢半拍，内圈连动作本身都被拖住。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>202 迟滞：感觉与动作错位，外圈慢半拍，内圈连动作本身都被拖住。</summary>
    internal sealed class S202System : AbilitySystem
    {
        internal S202System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.55f, "slow", 2.2f); // 内圈身心脱节
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 错位余痕留在目标身上
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 意动而身不至
        }
    }
}
